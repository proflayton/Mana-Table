using System.Collections.Immutable;
using System.Text.Json;
using Mana.Rules;
using Number = System.Numerics.BigInteger;

internal static class NativeRulesRegression
{
    private static readonly PlayerId First = new(10), Second = new(20);
    private static ImmutableDictionary<Color, Number> Mana(params (Color Color, int Count)[] parts)
        => parts.ToImmutableDictionary(part => part.Color, part => (Number)part.Count);
    private static readonly CardRules Mountain = new("Mountain", CardKind.Land, ManaCost.Free, TargetRule.None, [], Color.Red);
    private static readonly CardRules Island = Mountain with { Name = "Island", BasicMana = Color.Blue };
    private static readonly CardRules Bolt = new("Lightning Bolt", CardKind.Instant, new(0, Mana((Color.Red, 1))), TargetRule.Damageable, [new(EffectKind.Damage, 3)]);
    private static readonly CardRules Negate = new("Negate", CardKind.Instant, new(1, Mana((Color.Blue, 1))), TargetRule.NoncreatureSpell, [new(EffectKind.Counter)]);
    private static readonly CardRules Bear = new("Grizzly Bears", CardKind.Creature, new(1, Mana((Color.Green, 1))), TargetRule.None, [], Power: 2, Toughness: 2);
    private static MainPhasePosition Position(int players = 2) => new(
        Enumerable.Range(0, players).Select(index => new PlayerPosition(new(10 + index * 10), 3, Mana())).ToImmutableArray(),
        [new(new(1), Mountain, First, Zone.Battlefield), new(new(2), Bolt, First, Zone.Hand),
         new(new(3), Island, Second, Zone.Battlefield), new(new(4), Island, Second, Zone.Battlefield),
         new(new(5), Negate, Second, Zone.Hand), new(new(6), Bear, Second, Zone.Battlefield),
         new(new(7), Bolt, Second, Zone.Library)], First);
    private static ObjectRef Face(RulesKernel game, PlayerId viewer, int id) => game.View(viewer).Cards.Single(card => card.Object.Card.Value == id).Object;
    private static MoveResult Play(RulesKernel game, PlayerId actor, Move move) => game.Submit(actor, game.View(actor).Revision, move);
    private static void PassRound(RulesKernel game)
    {
        int count = game.View(First).Players.Count(player => !player.Eliminated);
        for (int index = 0; index < count; index++) {
            var actor = game.View(First).Priority!.Value;
            if (!Play(game, actor, new Move.Pass()).Accepted) throw new Exception("A legal native priority pass failed.");
        }
    }

    internal static async Task RunAsync(Action<bool, string> check)
    {
        var game = new RulesKernel(Position());
        check(game.View(First).Cards.All(card => card.Object.Card.Value is not (5 or 7))
                && game.View(Second).Cards.Any(card => card.Object.Card.Value == 5)
                && game.View(Second).Cards.All(card => card.Object.Card.Value != 7),
            "Native rules projections conceal opposing hands and every library face, using the same typed in-process model");
        var original = game.View(First);
        var denied = Play(game, First, new Move.Cast(Face(game, First, 2), new Target.Player(Second), Mana((Color.Red, 1))));
        check(denied.Rejection == Rejection.IllegalPayment && JsonSerializer.Serialize(game.View(First)) == JsonSerializer.Serialize(original),
            "An insufficient native payment leaves mana, zones, priority, revision and events unchanged");
        check(Play(game, First, new Move.TapForMana(Face(game, First, 1))).Events is [RuleEvent.ManaProduced]
                && game.View(First).Stack.IsEmpty && game.View(First).Priority == First,
            "A basic-land mana ability produces mana immediately without entering the stack or passing priority (CR 605)");
        var oldHand = Face(game, First, 2);
        var cast = Play(game, First, new Move.Cast(oldHand, new Target.Player(Second), Mana((Color.Red, 1))));
        check(cast.Accepted && game.View(First).Priority == First && game.View(First).Stack.Length == 1
                && game.View(First).Stack[0].Source.Incarnation != oldHand.Incarnation,
            "Casting atomically spends mana and creates a new stack incarnation while the caster retains priority (CR 400.7, 601, 117.3c)");
        Play(game, First, new Move.Pass());
        Play(game, Second, new Move.TapForMana(Face(game, Second, 3)));
        Play(game, Second, new Move.TapForMana(Face(game, Second, 4)));
        var boltId = game.View(Second).Stack[0].Id;
        check(Play(game, Second, new Move.Cast(Face(game, Second, 5), new Target.Spell(boltId), Mana((Color.Blue, 2)))).Accepted
                && game.View(First).Priority == Second && game.View(First).Stack.Length == 2,
            "A response can spend colored mana on a generic component and keeps its own controller's priority");
        PassRound(game);
        check(game.View(First).Stack.IsEmpty && game.View(First).Players.Single(player => player.Id == Second).Life == 3
                && game.View(First).Cards.Count(card => card.Zone == Zone.Graveyard) == 2 && game.View(First).Priority == First,
            "All players passing resolves the top response first; Negate counters the exact Bolt without applying its damage, then the active player gets priority (CR 117.4, 608)");
        check(Play(game, First, new Move.Cast(oldHand, new Target.Player(Second), Mana())).Rejection == Rejection.UnknownObject,
            "A former hand reference cannot be reused for the same physical card after it has changed zones");

        var responsePosition = Position();
        responsePosition = responsePosition with {
            Players = responsePosition.Players.SetItem(1, responsePosition.Players[1] with { Mana = Mana((Color.Red, 1)) }),
            Cards = responsePosition.Cards.SetItem(4, responsePosition.Cards[4] with { Rules = Bolt })
        };
        game = new(responsePosition);
        var originalTarget = Face(game, First, 6);
        Play(game, First, new Move.TapForMana(Face(game, First, 1)));
        Play(game, First, new Move.Cast(Face(game, First, 2), new Target.Permanent(originalTarget), Mana((Color.Red, 1))));
        Play(game, First, new Move.Pass());
        Play(game, Second, new Move.Cast(Face(game, Second, 5), new Target.Permanent(originalTarget), Mana((Color.Red, 1))));
        PassRound(game);
        var priorSpell = game.View(First).Stack.Single().Id;
        Play(game, First, new Move.Pass());
        var invalidated = Play(game, Second, new Move.Pass());
        check(invalidated.Events.OfType<RuleEvent.Countered>().Any(item => item.Stack == priorSpell && item.AllTargetsIllegal)
                && !invalidated.Events.OfType<RuleEvent.Damage>().Any() && game.View(First).Status == MatchStatus.Playing,
            "A target removed by a response makes the original spell fail on resolution instead of rebinding to its new zone incarnation (CR 608.2b)");

        game = new(Position());
        Play(game, First, new Move.TapForMana(Face(game, First, 1)));
        Play(game, First, new Move.Cast(Face(game, First, 2), new Target.Player(Second), Mana((Color.Red, 1))));
        PassRound(game);
        check(game.View(First) is { Status: MatchStatus.Won, Winner: { } winner, Priority: null } && winner == First
                && game.View(First).Players.Single(player => player.Id == Second).Eliminated,
            "Lethal damage causes rules loss and a winner before another priority window is published (CR 704.5a, 104)");

        game = new(Position());
        var creature = Face(game, First, 6);
        Play(game, First, new Move.TapForMana(Face(game, First, 1)));
        Play(game, First, new Move.Cast(Face(game, First, 2), new Target.Permanent(creature), Mana((Color.Red, 1))));
        PassRound(game);
        check(game.View(First).Cards.Single(card => card.Object.Card.Value == 6) is { Zone: Zone.Graveyard } grave
                && grave.Damage == 0 && grave.Object.Incarnation != creature.Incarnation && game.View(First).Status == MatchStatus.Playing,
            "Lethal creature damage is handled by state-based actions, and a zone move invalidates the old incarnation (CR 704.5g, 400.7)");

        game = new(Position(4));
        Play(game, First, new Move.TapForMana(Face(game, First, 1)));
        Play(game, First, new Move.Cast(Face(game, First, 2), new Target.Player(new(40)), Mana((Color.Red, 1))));
        Play(game, First, new Move.Pass()); Play(game, Second, new Move.Pass()); Play(game, new(30), new Move.Pass());
        check(game.View(First).Stack.Length == 1 && game.View(First).Priority == new PlayerId(40),
            "A four-player priority round cannot resolve after only three passes");
        Play(game, new(40), new Move.Pass());
        check(game.View(First).Players.Single(player => player.Id == new PlayerId(40)).Eliminated && game.View(First).Status == MatchStatus.Playing,
            "The fourth pass resolves the spell and removes only the defeated player from a multiplayer game");
        var stale = game.Submit(First, 0, new Move.Pass());
        check(stale.Rejection == Rejection.StaleRevision, "A stale native command cannot answer a newer priority window");
        var concession = game.Submit(Second, 0, new Move.Concede());
        check(concession.Accepted && game.View(First).Players.Single(player => player.Id == Second).Eliminated,
            "A non-priority player can concede through the authoritative rules owner even with a stale presentation revision (CR 104.3a)");
        PassRound(game);
        check(game.View(First).StepPassed && game.View(First).Priority == null,
            "An empty-stack pass round hands an explicit boundary to future turn structure rather than inventing a phase or timer");

        var interrupted = new RulesKernel(Position());
        Play(interrupted, First, new Move.TapForMana(Face(interrupted, First, 1)));
        Play(interrupted, First, new Move.Cast(Face(interrupted, First, 2), new Target.Player(Second), Mana((Color.Red, 1))));
        Play(interrupted, First, new Move.Pass());
        Play(interrupted, Second, new Move.TapForMana(Face(interrupted, Second, 3)));
        Play(interrupted, Second, new Move.Pass());
        check(interrupted.View(First).Stack.Length == 1 && interrupted.View(First).Priority == First,
            "A mana activation interrupts consecutive passes: an earlier pass cannot resolve the stack after a later action (CR 117.4)");
        Play(interrupted, First, new Move.Pass());
        check(interrupted.View(First).Status == MatchStatus.Won,
            "After a mana activation, a fresh complete pass round resolves normally without a presentation acknowledgment");

        game = new(Position());
        long revision = game.View(First).Revision; var source = Face(game, First, 1);
        var racing = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => Task.Run(() => game.Submit(First, revision, new Move.TapForMana(source)))));
        check(racing.Count(result => result.Accepted) == 1 && game.View(First).Players[0].Mana[Color.Red] == 1,
            "Concurrent commands serialize into one accepted transition without double-spending a tapped mana source");
        var huge = Number.One << 256;
        var largePosition = Position();
        game = new(largePosition with { Players = largePosition.Players.SetItem(0,
            largePosition.Players[0] with { Life = huge, Mana = Mana().Add(Color.Red, huge) }) });
        check(Play(game, First, new Move.TapForMana(Face(game, First, 1))).Accepted
                && game.View(First).Players[0].Mana[Color.Red] == huge + 1 && game.View(First).Players[0].Life == huge,
            "Rules quantities use arbitrary-precision integers instead of truncating or imposing a machine-sized life/mana limit");

        var position = Position(); var recorded = new List<(PlayerId Actor, long Revision, Move Move)>();
        game = new(position);
        void Record(PlayerId actor, Move move) {
            long at = game.View(actor).Revision;
            if (!game.Submit(actor, at, move).Accepted) throw new Exception("Replay setup rejected its valid move.");
            recorded.Add((actor, at, move));
        }
        Record(First, new Move.TapForMana(Face(game, First, 1)));
        Record(First, new Move.Cast(Face(game, First, 2), new Target.Player(Second), Mana((Color.Red, 1))));
        Record(First, new Move.Pass()); Record(Second, new Move.Pass());
        var replay = new RulesKernel(position);
        foreach (var action in recorded) check(replay.Submit(action.Actor, action.Revision, action.Move).Accepted, "A recorded accepted native move replays against the same revision");
        check(JsonSerializer.Serialize(game.View(First)) == JsonSerializer.Serialize(replay.View(First)),
            "The native main-phase cast/response/resolution slice replays deterministically without Java, IPC, delays or an AI-analysis dependency");
    }
}
