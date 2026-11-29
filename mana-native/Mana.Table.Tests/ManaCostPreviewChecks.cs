using System.Collections.Immutable;
using Mana.Contracts;
using Mana.Scenarios;

namespace Mana.Table;

// Authored wire values exercise presentation only; Java tests compare these
// cost shapes with real Forge casts and current payment inputs.
internal static class ManaCostPreviewChecks
{
    internal const string Henge = "cost-henge";
    internal static GameSnapshot State()
    {
        var state = ManaPaymentScenario.Snapshot(0);
        Card[] battlefield = [new() { VisualId = "cost-dreadmaw", Name = "Colossal Dreadmaw", Type = "Creature — Dinosaur",
            ManaCost = "{4}{G}{G}", Power = 6, Toughness = 6, Text = "Trample" },
            .. Enumerable.Range(0, 4).Select(index => new Card { VisualId = "cost-forest-" + index, Name = "Forest", Type = "Basic Land — Forest" })];
        var henge = new Card { VisualId = Henge, Name = "The Great Henge", ArtSet = "cmm", CollectorNumber = "294",
            ManaCost = "{7}{G}{G}", Type = "Legendary Artifact",
            Text = "This spell costs {X} less to cast, where X is the greatest power among creatures you control.\n{T}: Add {G}{G}. You gain 2 life.\nWhenever a nontoken creature you control enters, put a +1/+1 counter on it and draw a card." };
        return state with { DecisionOwnerId = 0, PriorityPlayerId = 0, Players = state.Players.Select(player => player with {
            Zones = player.Zones.Select(zone => zone.Name == "Battlefield"
                ? zone with { Count = player.Id == 0 ? battlefield.Length : 0, Cards = player.Id == 0 ? [.. battlefield] : [] }
                : zone.Name == "Hand" && player.Id == 0 ? zone with { Count = 1, Cards = [henge] } : zone).ToImmutableArray()
        }).ToImmutableArray() };
    }

    internal static SourceActionSet Catalog(GameSnapshot state, string key, int generic = 1, SemanticKnowledge knowledge = SemanticKnowledge.Known)
    {
        var source = state.Viewer!.Zones.SelectMany(zone => zone.Cards).Single(card => card.Key == key);
        var funding = new ManaFundingContext(SemanticKnowledge.Known, state.Viewer.Mana,
            state.Viewer.Zone("Battlefield").Cards.Where(card => card.Name == "Forest").Select(card => new ManaFundingSource(card.VisualId,
                [new([new(ActionCostKind.Tap, 1, true, "")], new(SemanticKnowledge.Known,
                    [new(ImmutableDictionary<string, int>.Empty.Add("G", 1))]), SemanticKnowledge.Known)])).ToImmutableArray());
        return new(state.Id, state.Decision!.Id, key, source.VisualId,
            [new("cost-cast", "cast", "Cast " + source.Name) { CostPreview = new(
                [new(ActionCostKind.Mana, generic, false, "") { ManaSymbols = ["{G}", "{G}"] }], knowledge, funding) }]) { Revision = state.Revision };
    }
}
