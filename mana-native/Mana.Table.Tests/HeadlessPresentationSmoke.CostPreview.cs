using Mana.Contracts;
using System.Collections.Immutable;

namespace Mana.Table;

internal static partial class HeadlessPresentationSmoke
{
    private static void CheckAdjustedCostPreview(string profile, Action<bool, string> check, List<object> trace, List<object> performance)
    {
        var state = ManaCostPreviewChecks.State();
        using var run = new Runner(profile, "adjusted-cost-preview", state, trace, performance);
        int generic = 1;
        var knowledge = SemanticKnowledge.Known;
        run.Engine.SourceActionRead = (_, _, key) => ManaCostPreviewChecks.Catalog(run.Engine.State, key, generic, knowledge);
        run.Tick("initial-cost-board");
        run.ClickCard(ManaCostPreviewChecks.Henge);
        run.Until(() => run.View.ManaJourney?.Symbols.SequenceEqual(["{1}", "{G}"]) == true, "read-discounted-henge");
        check(Text(run.Frame).Contains("CURRENT SPELL COST") && run.Engine.Replies.Count == 0
            && run.View.ManaJourney!.Parts.Any(part => part.Symbol == "{G}" && part.Count == 2)
            && run.Engine.State.Viewer!.Zone("Battlefield").Cards.All(card => !card.Tapped),
            "Reading The Great Henge shows the current {1}{G}{G} beside its printed {7}{G}{G} without tapping or casting");
        generic = 5; run.Present(state);
        run.Until(() => run.View.ManaJourney?.Symbols.SequenceEqual(["{5}", "{G}"]) == true, "replace-current-cost");
        check(Text(run.Frame).Contains("CURRENT SPELL COST") && run.Engine.Replies.Count == 0,
            "A changed source revision withdraws the old discount and reads the new bill");
        knowledge = SemanticKnowledge.Unknown; generic = 7; run.Present(state);
        run.Until(() => run.View.ManaJourney?.Advice == "Cost may change when casting", "read-base-only-cost");
        check(Text(run.Frame).Contains("BASE SPELL COST") && !Text(run.Frame).Contains("CURRENT SPELL COST")
            && run.Engine.Replies.Count == 0, "An unknown adjustment labels its requirements as a base cost instead of an actual casting price");
        foreach (var certainty in new[] { SemanticKnowledge.Known, SemanticKnowledge.Unknown }) {
            var commander = new Card { VisualId = "cost-rhys", Name = "Rhys the Redeemed", ManaCost = "{G/W}",
                Type = "Legendary Creature — Elf Warrior", Power = 1, Toughness = 1, CommanderTax = 2 };
            var command = state with { Players = state.Players.Select(player => player.Id != 0 ? player : player with {
                Zones = player.Zones.Select(zone => zone.Name == "Hand" ? zone with { Count = 0, Cards = [] }
                    : zone.Name == "Command" ? zone with { Count = 1, Cards = [commander] } : zone).ToImmutableArray()
            }).ToImmutableArray() };
            using var taxed = new Runner(profile, "commander-preview-" + certainty, command, trace, performance);
            taxed.Engine.SourceActionRead = (_, _, key) => {
                var catalog = ManaCostPreviewChecks.Catalog(taxed.Engine.State, key, certainty == SemanticKnowledge.Known ? 2 : 0, certainty);
                var action = catalog.Actions.Single();
                return catalog with { Actions = [action with { CostPreview = action.CostPreview! with {
                    Costs = [new(ActionCostKind.Mana, certainty == SemanticKnowledge.Known ? 2 : 0, false, "") { ManaSymbols = ["{G/W}"] }]
                } }] };
            };
            taxed.Tick("commander-board"); taxed.ClickCard(commander.VisualId);
            taxed.Until(() => taxed.View.ManaJourney?.Symbols.SequenceEqual(["{2}", "{G/W}"]) == true, "commander-current-bill");
            check(taxed.View.ManaJourney!.Symbols.SequenceEqual(["{2}", "{G/W}"]) && taxed.Engine.Replies.Count == 0,
                "Commander tax appears exactly once for " + certainty + " source cost metadata");
        }
    }
}
