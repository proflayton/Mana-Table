using System.Collections.Immutable;
using Mana.Contracts;
using Mana.Magic;
using Mana.Renderer;
using Mana.Scenarios;
using Mana.Table.Presentation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Point = Microsoft.Xna.Framework.Point;
using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;

namespace Mana.Table;

internal static class CombatPlayerTotalsChecks
{
    internal static GameSnapshot State(int power = 1)
    {
        var source = FourPlayerTableScenario.Create()[0].Snapshot;
        int owner = source.ViewerId;
        var defenders = source.Players.Where(player => player.Id != owner).ToArray();
        var tokens = Enumerable.Range(0, 100).Select(index => new Card {
            Key = "token-key-" + index, VisualId = "token-" + index, CombatId = "token-" + index,
            Name = "Saproling", Type = "Token Creature - Saproling", GamePieceType = "token",
            ArtSet = "tsoc", CollectorNumber = "18",
            Power = power, Toughness = power, Attacking = true
        }).ToImmutableArray();
        return source with {
            Revision = 10, BoardRevision = 10, Phase = "Declare attackers", PhaseKey = "COMBAT_DECLARE_ATTACKERS", Stack = [], ActivePlayerId = owner,
            DecisionOwnerId = owner,
            Decision = new("combat-totals-10", new(), new AttackPayload(new("Confirm attackers", true))),
            Players = source.Players.Select(player => player with {
                States = [], Priority = player.Id == owner,
                Zones = player.Zones.Select(zone => player.Id != owner || zone.Name != "Battlefield" ? zone
                    : zone with { Count = tokens.Length, Cards = tokens }).ToImmutableArray()
            }).ToImmutableArray(),
            Combat = new(tokens.Select((card, index) => {
                    var defender = defenders[index < 60 ? 0 : 1];
                    return new Attack(card.CombatId, defender.Id, [], []) {
                        Defender = new("player", defender.Id.ToString(), defender.Id, defender.Name)
                    };
                }).ToImmutableArray(),
                tokens.Select(card => new AttackOption(card.CombatId, defenders.Select(player =>
                    new Defender("player", player.Id.ToString(), player.Id, player.Name)).ToImmutableArray())).ToImmutableArray(), null)
                { DeclarationId = "combat-totals-declaration" }
        };
    }

    internal static void Run(string profile, Action<bool, string> check)
    {
        var state = State();
        int first = state.Combat!.Attackers[0].DefendingPlayerId, second = state.Combat.Attackers[^1].DefendingPlayerId;
        var totals = CombatGuide.PlayerAttackTotals(state);
        check(totals.Single(total => total.PlayerId == first) is { Attackers: 60, KnownPower: 60, UnknownPower: 0 }
                && totals.Single(total => total.PlayerId == second) is { Attackers: 40, KnownPower: 40 },
            "One hundred equivalent tokens count as one hundred occurrences, with independent totals for each actual player");
        var grouped = TableScene.Build(state with { Decision = null }, new(20, 60), null, null, false, _ => false,
            sharedTableStudy: true, groupCombatCandidates: true).Seat(state.ViewerId).Cohorts;
        check(grouped.Count == 2 && grouped.Select(cohort => cohort.MemberIds.Count).Order().SequenceEqual(new[] { 40, 60 })
                && totals.Sum(total => total.Attackers) == grouped.Sum(cohort => cohort.MemberIds.Count),
            "Grouping the same combat into two equivalent formations retains all hundred contributors in the player totals");
        var special = state with { Players = state.Players.Select(player => player.Id != state.ViewerId ? player : player with {
            Zones = player.Zones.Select(zone => zone.Name != "Battlefield" ? zone : zone with {
                Cards = zone.Cards.Select((card, index) => index switch {
                    0 => card with { Power = null }, 1 => card with { Power = -3 },
                    2 or 3 => card with { Power = int.MaxValue }, _ => card
                }).ToImmutableArray()
            }).ToImmutableArray()
        }).ToImmutableArray() };
        var partial = CombatGuide.PlayerAttackTotals(special).Single(total => total.PlayerId == first);
        check(partial.KnownPower == 2L * int.MaxValue + 56 && partial.UnknownPower == 1 && partial.Power.EndsWith('+'),
            "Unknown public strength is explicit, negative power cannot subtract damage potential, and large totals do not overflow");
        var endpoints = state with { Combat = state.Combat with { Attackers = [
            state.Combat.Attackers[0] with { Defender = new("card", "planeswalker", first, "Planeswalker") },
            state.Combat.Attackers[1] with { HasDefender = false },
            state.Combat.Attackers[2] with { Defender = null }
        ] } };
        check(CombatGuide.PlayerAttackTotals(endpoints).Single() is { Attackers: 1, KnownPower: 1 },
            "Attacks on permanents and departed defenders do not inflate a player's direct attack total; legacy player assignments remain readable");
        check(CombatGuide.PlayerAttackTotals(state with { Combat = null }).IsEmpty,
            "The attack total retires with its actual combat");

        foreach (var size in new[] { new Point(1000, 740), new Point(1540, 980) })
        foreach (float scale in new[] { 1f, 1.3f }) {
            string path = Path.Combine(profile, $"combat-player-totals-{size.X}-{scale}");
            Directory.CreateDirectory(path);
            new PlayPreferences { Automatic = false, ReducedMotion = true, Sounds = false, TextScale = scale }.Save(path);
            var engine = new InteractionScenarioEngine(); engine.Present(state);
            using var run = new PresentationRun(TestTableServices.For(engine), path, state, size);
            run.EnableLiveTableStudy();
            void Tick() => run.Tick(TimeSpan.FromSeconds(.05), new MouseState(-100, -100, 0,
                ButtonState.Released, default, default, default, default));
            Tick(); Tick();
            void Caption(int id, string text) {
                check(run.View.ReadoutPlans.TryGetValue(id, out var plan)
                        && plan.Text.Any(item => item.Role == SeatReadoutTextRole.Incoming && item.Text == text)
                        && run.Frame.Drawing.Commands.OfType<DrawCommand.Text>().Any(item => item.Value == text),
                    "The actual defender readout paints " + text + " at " + size.X + "/" + scale);
                var bounds = run.View.ReadoutPlans[id].Text.Single(item => item.Role == SeatReadoutTextRole.Incoming).Bounds;
                var commands = run.Frame.Drawing.Commands.ToArray();
                int label = Array.FindIndex(commands, command => command is DrawCommand.Text value && value.Value == text);
                int lastArrow = Array.FindLastIndex(commands, command => command is DrawCommand.Arrow);
                check(commands.Skip(lastArrow + 1).Take(label - lastArrow - 1)
                        .OfType<DrawCommand.Fill>().Any(fill => fill.Bounds == bounds && fill.Color.A == 255),
                    "An opaque measured backdrop separates every digit from the attack arrows before its label is painted");
            }
            Caption(first, "60 power \u00b7 60 attackers"); Caption(second, "40 power \u00b7 40 attackers");
            check(run.View.TableScene!.Seat(state.ViewerId).Cohorts.Sum(cohort => cohort.MemberIds.Count) == 100,
                "The total preserves every token in the existing physical formations");
            var moved = state with { Revision = 11, BoardRevision = 11, Combat = state.Combat with {
                Attackers = state.Combat.Attackers.Select((attack, index) => index == 0 ? attack with {
                    DefendingPlayerId = second, Defender = state.Combat.Attackers[^1].Defender
                } : attack).ToImmutableArray()
            } };
            run.QueueObservation(moved); Tick(); Tick();
            Caption(first, "59 power \u00b7 59 attackers"); Caption(second, "41 power \u00b7 41 attackers");
            var recalled = moved with { Revision = 12, BoardRevision = 12,
                Combat = moved.Combat with { Attackers = moved.Combat.Attackers.Where(attack => attack.DefendingPlayerId != first).ToImmutableArray() } };
            run.QueueObservation(recalled); Tick(); Tick();
            check(run.View.ReadoutPlans[first].Text.All(item => item.Role != SeatReadoutTextRole.Incoming),
                "Recalling the final attacker withdraws the previous defender total");
            var strengthened = recalled with { Revision = 13, BoardRevision = 13, Players = recalled.Players.Select(player => player.Id != recalled.ViewerId ? player : player with {
                Zones = player.Zones.Select(zone => zone.Name != "Battlefield" ? zone : zone with {
                    Cards = zone.Cards.Select(card => card.CombatId == "token-0" ? card with { Power = 5 } : card).ToImmutableArray()
                }).ToImmutableArray()
            }).ToImmutableArray() };
            run.QueueObservation(strengthened); Tick(); Tick();
            Caption(second, "45 power \u00b7 41 attackers");
            run.QueueObservation(strengthened with { Revision = 14, BoardRevision = 14, Combat = null, Decision = null }); Tick(); Tick();
            check(run.View.ReadoutPlans.Values.SelectMany(plan => plan.Text).All(item => item.Role != SeatReadoutTextRole.Incoming)
                    && engine.Replies.Count == 0,
                "Combat departure clears every running total without the readout submitting any game command");
        }
    }
}
