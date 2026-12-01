using System.Collections.Immutable;
using Number = System.Numerics.BigInteger;

namespace Mana.Rules;

// Research kernel, starting at a prepared main-phase position. No shipping
// composition references this assembly. Turn structure and broader effects are
// subsequent work; an empty-stack pass round yields an explicit step boundary.
public sealed class RulesKernel
{
    public const string RulesEdition = "2026-11-06";
    private sealed record Player(PlayerId Id, Number Life, bool Eliminated, ImmutableDictionary<Color, Number> Mana);
    private sealed record Card(CardId Id, long Incarnation, CardRules Rules, PlayerId Owner, Zone Zone, bool Tapped = false, Number Damage = default)
    {
        internal ObjectRef Ref => new(Id, Incarnation);
    }
    private sealed record Pending(StackId Id, ObjectRef Source, PlayerId Controller, Target? Target);
    private sealed record State(long Revision, ImmutableArray<Player> Players, ImmutableDictionary<CardId, Card> Cards,
        ImmutableArray<Pending> Stack, PlayerId Active, PlayerId? Priority, int Passes, long NextStack,
        MatchStatus Status = MatchStatus.Playing, PlayerId? Winner = null, bool StepPassed = false);
    private readonly object gate = new();
    private State state;

    public RulesKernel(MainPhasePosition position)
    {
        ArgumentNullException.ThrowIfNull(position);
        if (position.Players.IsDefault || position.Players.Length is < 2 or > 6 || position.Cards.IsDefault
            || position.Players.Any(player => player == null || player.Id.Value < 0 || player.Life <= 0 || !ValidPool(player.Mana))
            || position.Players.Select(player => player.Id).Distinct().Count() != position.Players.Length
            || !position.Players.Any(player => player.Id == position.Active)
            || position.Cards.Any(card => card == null || card.Id.Value < 0 || !Enum.IsDefined(card.Zone) || card.Zone == Zone.Stack
                || !position.Players.Any(player => player.Id == card.Owner) || !ValidRules(card.Rules)
                || card.Zone == Zone.Battlefield && card.Rules.Kind is not (CardKind.Land or CardKind.Creature))
            || position.Cards.Select(card => card.Id).Distinct().Count() != position.Cards.Length)
            throw new ArgumentException("The prepared position must use the kernel's supported, typed rules.");
        state = new(0, position.Players.Select(player => new Player(player.Id, player.Life, false, player.Mana)).ToImmutableArray(),
            position.Cards.ToImmutableDictionary(card => card.Id, card => new Card(card.Id, 0, card.Rules, card.Owner, card.Zone)),
            [], position.Active, position.Active, 0, 1);
    }

    public GameView View(PlayerId viewer)
    {
        lock (gate) {
            if (!state.Players.Any(player => player.Id == viewer)) throw new ArgumentException("Unknown viewer.");
            return new(state.Revision, state.Status, state.Active, state.Priority, state.Winner,
                state.Players.Select(player => new PlayerView(player.Id, player.Life, player.Eliminated,
                    state.Cards.Values.Count(card => card.Owner == player.Id && card.Zone == Zone.Hand),
                    state.Cards.Values.Count(card => card.Owner == player.Id && card.Zone == Zone.Library), player.Mana)).ToImmutableArray(),
                state.Cards.Values.Where(card => card.Zone != Zone.Library && (card.Zone != Zone.Hand || card.Owner == viewer))
                    .OrderBy(card => card.Id.Value).Select(card => new CardView(card.Ref, card.Rules.Name, card.Rules.Kind, card.Owner, card.Zone, card.Tapped, card.Damage)).ToImmutableArray(),
                state.Stack.Select(item => new SpellView(item.Id, item.Source, item.Controller, item.Target)).ToImmutableArray(), state.StepPassed);
        }
    }

    // One serialized owner and one immutable commit. Admission never changes
    // state; rejected payments, stale objects and stale revisions spend nothing.
    public MoveResult Submit(PlayerId actor, long expectedRevision, Move move)
    {
        ArgumentNullException.ThrowIfNull(move);
        lock (gate) {
            Rejection denied = Admit(state, actor, expectedRevision, move);
            if (denied != Rejection.None) return new(false, denied, state.Revision, []);
            var events = ImmutableArray.CreateBuilder<RuleEvent>();
            var next = Apply(state, actor, move, events);
            Validate(next);
            state = next with { Revision = state.Revision + 1 };
            return new(true, Rejection.None, state.Revision, events.ToImmutable());
        }
    }

    private static Rejection Admit(State state, PlayerId actor, long revision, Move move)
    {
        if (state.Status != MatchStatus.Playing || !state.Players.Any(player => player.Id == actor && !player.Eliminated)) return Rejection.Finished;
        // CR 104.3a: concession does not require priority or a current UI revision.
        if (move is Move.Concede) return Rejection.None;
        if (revision != state.Revision) return Rejection.StaleRevision;
        if (state.StepPassed) return Rejection.StepBoundary;
        if (state.Priority != actor) return Rejection.NotYourPriority;
        if (move is Move.Pass) return Rejection.None;
        var reference = move switch { Move.Cast cast => cast.Card, Move.TapForMana mana => mana.Source, _ => default };
        if (!Current(state, reference, out var card) || card.Owner != actor) return Rejection.UnknownObject;
        if (move is Move.TapForMana) return card.Zone == Zone.Battlefield && card.Rules.Kind == CardKind.Land
            && card.Rules.BasicMana != null && !card.Tapped ? Rejection.None : Rejection.InvalidManaSource;
        if (move is not Move.Cast casting || card.Zone != Zone.Hand || card.Rules.Kind == CardKind.Land) return Rejection.IllegalTiming;
        if (card.Rules.Kind != CardKind.Instant && (actor != state.Active || !state.Stack.IsEmpty)) return Rejection.IllegalTiming;
        if (!LegalTarget(state, card.Rules.Target, casting.Target)) return Rejection.IllegalTarget;
        var pool = state.Players.Single(player => player.Id == actor).Mana;
        var cost = card.Rules.Cost;
        if (!ValidPool(casting.Payment) || casting.Payment.Any(part => part.Value > pool.GetValueOrDefault(part.Key))
            || cost.Colored.Any(part => casting.Payment.GetValueOrDefault(part.Key) < part.Value)
            || Sum(casting.Payment.Values) != cost.Generic + Sum(cost.Colored.Values))
            return Rejection.IllegalPayment;
        return Rejection.None;
    }

    private static State Apply(State state, PlayerId actor, Move move, ImmutableArray<RuleEvent>.Builder events)
    {
        if (move is Move.Concede) {
            var next = Lose(state, actor, true, events);
            return Stabilize(next with { Passes = 0, Priority = next.Priority == actor ? Next(next, actor) : next.Priority }, events);
        }
        if (move is Move.TapForMana mana) {
            var source = state.Cards[mana.Source.Card]; var color = source.Rules.BasicMana!.Value;
            var player = state.Players.Single(player => player.Id == actor);
            events.Add(new RuleEvent.ManaProduced(source.Ref, actor, color));
            return state with { Passes = 0, Cards = state.Cards.SetItem(source.Id, source with { Tapped = true }),
                Players = Replace(state.Players, player with { Mana = player.Mana.SetItem(color, checked(player.Mana.GetValueOrDefault(color) + 1)) }) };
        }
        if (move is Move.Cast cast) {
            var player = state.Players.Single(player => player.Id == actor);
            var pool = player.Mana;
            foreach (var part in cast.Payment) pool = pool.SetItem(part.Key, pool.GetValueOrDefault(part.Key) - part.Value);
            var next = MoveCard(state, state.Cards[cast.Card.Card], Zone.Stack, events);
            var source = next.Cards[cast.Card.Card]; var id = new StackId(state.NextStack);
            events.Add(new RuleEvent.Cast(id, source.Ref, actor, cast.Target));
            // CR 117.3c: the caster retains priority, including after a response.
            return next with { Players = Replace(next.Players, player with { Mana = pool }), Passes = 0,
                NextStack = state.NextStack + 1, Stack = next.Stack.Add(new(id, source.Ref, actor, cast.Target)) };
        }
        int passes = state.Passes + 1;
        if (passes < state.Players.Count(player => !player.Eliminated)) {
            var priority = Next(state, actor); events.Add(new RuleEvent.Priority(priority));
            return state with { Priority = priority, Passes = passes };
        }
        if (state.Stack.IsEmpty) {
            events.Add(new RuleEvent.StepPassed());
            return state with { Passes = 0, Priority = null, StepPassed = true };
        }
        return Resolve(state with { Passes = 0 }, events);
    }

    private static State Resolve(State state, ImmutableArray<RuleEvent>.Builder events)
    {
        var item = state.Stack[^1]; var card = state.Cards[item.Source.Card];
        var next = state with { Stack = state.Stack.RemoveAt(state.Stack.Length - 1) };
        if (!LegalTarget(state, card.Rules.Target, item.Target)) {
            next = MoveCard(next, card, Zone.Graveyard, events);
            events.Add(new RuleEvent.Countered(item.Id, true));
        } else if (card.Rules.Kind == CardKind.Creature) {
            next = MoveCard(next, card, Zone.Battlefield, events);
            events.Add(new RuleEvent.Resolved(item.Id));
        } else {
            foreach (var effect in card.Rules.Effects) {
                if (effect.Kind == EffectKind.Counter && item.Target is Target.Spell spell) {
                    var removed = next.Stack.Single(target => target.Id == spell.Id);
                    next = MoveCard(next, next.Cards[removed.Source.Card], Zone.Graveyard, events) with { Stack = next.Stack.Remove(removed) };
                    events.Add(new RuleEvent.Countered(removed.Id, false));
                } else if (effect.Kind == EffectKind.Damage) {
                    if (item.Target is Target.Player playerTarget) {
                        var player = next.Players.Single(player => player.Id == playerTarget.Id);
                        next = next with { Players = Replace(next.Players, player with { Life = checked(player.Life - effect.Amount) }) };
                    } else if (item.Target is Target.Permanent permanent) {
                        var recipient = next.Cards[permanent.Object.Card];
                        next = next with { Cards = next.Cards.SetItem(recipient.Id, recipient with { Damage = checked(recipient.Damage + effect.Amount) }) };
                    }
                    events.Add(new RuleEvent.Damage(card.Ref, item.Target!, effect.Amount));
                }
            }
            next = MoveCard(next, next.Cards[card.Id], Zone.Graveyard, events);
            events.Add(new RuleEvent.Resolved(item.Id));
        }
        next = Stabilize(next, events);
        if (next.Status == MatchStatus.Playing) {
            var priority = next.Players.Any(player => player.Id == next.Active && !player.Eliminated) ? next.Active : Next(next, next.Active);
            events.Add(new RuleEvent.Priority(priority)); next = next with { Priority = priority };
        }
        return next;
    }

    private static State Stabilize(State state, ImmutableArray<RuleEvent>.Builder events)
    {
        var next = state;
        // CR 704.5a/g. This literal subset has no replacements, prevention,
        // continuous modifiers or death triggers; those require later modules.
        foreach (var card in state.Cards.Values.Where(card => card.Zone == Zone.Battlefield
            && card.Rules.Kind == CardKind.Creature && card.Damage >= card.Rules.Toughness)) next = MoveCard(next, card, Zone.Graveyard, events);
        foreach (var player in state.Players.Where(player => !player.Eliminated && player.Life <= 0)) next = Lose(next, player.Id, false, events);
        var remaining = next.Players.Where(player => !player.Eliminated).ToArray();
        if (remaining.Length <= 1) {
            PlayerId? winner = remaining.Length == 1 ? remaining[0].Id : null;
            events.Add(new RuleEvent.Ended(winner));
            next = next with { Status = winner == null ? MatchStatus.Drawn : MatchStatus.Won, Winner = winner, Priority = null };
        }
        return next;
    }

    private static State Lose(State state, PlayerId id, bool conceded, ImmutableArray<RuleEvent>.Builder events)
    {
        var player = state.Players.Single(player => player.Id == id);
        events.Add(new RuleEvent.Lost(id, conceded));
        var owned = state.Cards.Values.Where(card => card.Owner == id).Select(card => card.Id).ToHashSet();
        return state with { Players = Replace(state.Players, player with { Eliminated = true }), Cards = state.Cards.RemoveRange(owned),
            Stack = state.Stack.Where(item => !owned.Contains(item.Source.Card)).ToImmutableArray() };
    }
    private static State MoveCard(State state, Card card, Zone zone, ImmutableArray<RuleEvent>.Builder events)
    {
        var moved = card with { Incarnation = card.Incarnation + 1, Zone = zone, Tapped = false, Damage = 0 };
        events.Add(new RuleEvent.Moved(card.Ref, moved.Ref, card.Zone, zone));
        return state with { Cards = state.Cards.SetItem(card.Id, moved) };
    }
    private static bool Current(State state, ObjectRef reference, out Card card)
        => state.Cards.TryGetValue(reference.Card, out card!) && card.Incarnation == reference.Incarnation;
    private static bool LegalTarget(State state, TargetRule rule, Target? target) => (rule, target) switch {
        (TargetRule.None, null) => true,
        (TargetRule.Damageable, Target.Player player) => state.Players.Any(candidate => candidate.Id == player.Id && !candidate.Eliminated),
        (TargetRule.Damageable, Target.Permanent card) => Current(state, card.Object, out var current)
            && current.Zone == Zone.Battlefield && current.Rules.Kind == CardKind.Creature,
        (TargetRule.NoncreatureSpell, Target.Spell spell) => state.Stack.Any(item => item.Id == spell.Id
            && state.Cards[item.Source.Card].Rules.Kind != CardKind.Creature),
        _ => false
    };
    private static PlayerId Next(State state, PlayerId after)
    {
        int start = Enumerable.Range(0, state.Players.Length).Single(index => state.Players[index].Id == after);
        for (int offset = 1; offset <= state.Players.Length; offset++) {
            var candidate = state.Players[(start + offset) % state.Players.Length];
            if (!candidate.Eliminated) return candidate.Id;
        }
        return after;
    }
    private static ImmutableArray<Player> Replace(ImmutableArray<Player> players, Player player)
        => players.Select(current => current.Id == player.Id ? player : current).ToImmutableArray();
    private static Number Sum(IEnumerable<Number> values) => values.Aggregate(Number.Zero, (total, value) => total + value);
    private static bool ValidPool(ImmutableDictionary<Color, Number>? pool) => pool != null && pool.All(part => Enum.IsDefined(part.Key) && part.Value >= 0);
    private static bool ValidRules(CardRules? rules) => rules != null && !string.IsNullOrWhiteSpace(rules.Name) && Enum.IsDefined(rules.Kind)
        && rules.Cost != null && rules.Cost.Generic >= 0 && ValidPool(rules.Cost.Colored) && !rules.Effects.IsDefault
        && Enum.IsDefined(rules.Target) && rules.Effects.Length <= 1 && rules.Effects.All(effect => effect != null && Enum.IsDefined(effect.Kind)
            && (effect.Kind == EffectKind.Damage ? effect.Amount > 0 && rules.Target == TargetRule.Damageable
                : effect.Amount == 0 && rules.Target == TargetRule.NoncreatureSpell))
        && (rules.BasicMana == null || Enum.IsDefined(rules.BasicMana.Value) && rules.Kind == CardKind.Land)
        && (rules.Kind is CardKind.Land or CardKind.Creature ? rules.Target == TargetRule.None && rules.Effects.IsEmpty : !rules.Effects.IsEmpty)
        && (rules.Kind != CardKind.Creature || rules.Power >= 0 && rules.Toughness > 0);
    private static void Validate(State state)
    {
        if (state.Players.Any(player => !ValidPool(player.Mana)) || state.Stack.Select(item => item.Id).Distinct().Count() != state.Stack.Length
            || state.Stack.Any(item => !Current(state, item.Source, out var source) || source.Zone != Zone.Stack)
            || state.Cards.Values.Count(card => card.Zone == Zone.Stack) != state.Stack.Length
            || state.Priority is { } owner && !state.Players.Any(player => player.Id == owner && !player.Eliminated))
            throw new InvalidOperationException("The native rules transition did not preserve its invariants.");
    }
}
