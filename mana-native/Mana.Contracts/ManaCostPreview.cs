using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Mana.Contracts;

// Reading a proposed bill and resource witness never grants payment authority.
// Known costs include current deterministic adjustments and commander tax.
// Unknown costs are base requirements; casting choices may still change them.
// The actual bill and current spending controls still belong to the live input.
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ManaCostPreview(ImmutableArray<ActionCost> Costs, SemanticKnowledge ManaCostKnowledge,
    ManaFundingContext Funding);
