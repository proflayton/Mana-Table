using System.Collections.Immutable;
using Mana.Contracts;
using Mana.Planning;

internal static class ManaMaximumRegression
{
    internal static void Run(Action<bool, string> check)
    {
        var funding = Funding(Source("ring", ("C", 2)), Source("forest", ("G", 1)), Source("island", ("U", 1)),
            new("dual", [Route(("G", 1)), Route(("U", 1))]));
        check(ManaMaximumPlanner.Available(funding) is { Value: 5, Exact: true, Limited: false },
            "Available mana counts Sol Ring's two units and each flexible physical source only once");
        check(ManaMaximumPlanner.ForX(Numeric(funding, "{X}", "{G}", "{U}")) is { Value: 3, Exact: true },
            "Maximum X reserves the fixed green and blue requirements instead of displaying the total mana count");
        check(ManaMaximumPlanner.ForX(Numeric(funding, "{X}", "{X}")) is { Value: 2, Exact: true },
            "Repeated X symbols divide the available budget across every occurrence");
        check(ManaMaximumPlanner.ForX(Numeric(funding, "{X}", "{X}", "{U}") with {
                Costs = [new(ActionCostKind.Mana, 1, false, "") { ManaSymbols = ["{X}", "{X}", "{U}"] }]
            }) is { Value: 1 }, "Maximum X also reserves a fixed generic cost");
        check(ManaMaximumPlanner.ForX(Numeric(Funding(new ManaFundingSource("only-dual", [Route(("U", 1)), Route(("G", 1))])), "{X}", "{G}", "{U}"))
                is { Value: null }, "One dual land cannot supply both fixed colored requirements even at X zero");
        check(ManaMaximumPlanner.ForX(Numeric(funding, "{X}"), new(0, 2)) is { Value: 2 },
            "A rules-owned numeric upper bound also limits the displayed affordable X");
        check(ManaMaximumPlanner.ForX(Numeric(funding, "{X}"), new(6, 10)) is { Value: null },
            "An unaffordable minimum does not become an invented affordable zero");
        var floating = funding with { Pool = ImmutableDictionary<string, int>.Empty.Add("C", 2) };
        check(ManaMaximumPlanner.Available(floating) is { Value: 7, Floating: 2 }, "Floating mana and untapped sources share one total without double counting");
        var partial = funding with { Knowledge = SemanticKnowledge.Unknown };
        check(ManaMaximumPlanner.Available(partial) is { Value: 5, Exact: false }
                && ManaMaximumPlanner.ForX(Numeric(partial, "{X}")) is { Value: 5, Exact: false },
            "A useful incomplete source subset remains a lower bound rather than a certified global maximum");
        check(ManaMaximumPlanner.ForX(Numeric(funding, "{X}") with { ManaCostKnowledge = SemanticKnowledge.Unknown })
                is { Value: 5, Exact: false }, "Nominal costs keep maximum X explicitly estimated before cost adjustments");
        var unknown = Funding(Source("safe", ("C", 2)), new("filter", [Route(("U", 2)) with {
            Eligibility = SemanticKnowledge.Unknown, Costs = [new(ActionCostKind.Mana, 1, false, ""), new(ActionCostKind.Tap, 1, true, "")]
        }]));
        check(ManaMaximumPlanner.Available(unknown) is { Value: 2, Exact: false },
            "A filter's output is not added as free mana when its activation needs prerequisite funding");
        var activation = Numeric(Funding(Source("origin", ("C", 10)), Source("other", ("C", 2))), "{X}") with {
            SourceCardId = "origin", Costs = [new(ActionCostKind.Mana, 0, false, "") { ManaSymbols = ["{X}"] }, new(ActionCostKind.Tap, 1, true, "")]
        };
        check(ManaMaximumPlanner.ForX(activation) is { Value: 2 }, "A tapped initiating source cannot also fund its own X activation");
        var shared = Funding(new ManaFundingSource("shared", [Route(("C", 1)), Route(("U", 1)) with {
            Costs = [new(ActionCostKind.Sacrifice, 1, true, "")]
        }, Route(("C", 3)) with { Costs = [new(ActionCostKind.Tap, 1, true, ""), new(ActionCostKind.Sacrifice, 1, true, "")] }]));
        check(ManaMaximumPlanner.Available(shared) is { Value: 3 }, "Tap and consume routes respect their shared physical resource state");
        check(ManaMaximumPlanner.Available(funding, workLimit: 1) is { Value: null, Limited: true, WorkSpent: 1 },
            "A bounded estimate cannot hang the UI or label an unfinished search as exact");
        check(ManaMaximumPlanner.Available(Funding(Source("one", ("C", 1024)), Source("two", ("C", 1024))))
                is { Value: 1024, Exact: false, Limited: true }, "The solver's numeric bound is visible as partial knowledge rather than an invented maximum");
        foreach (int generic in Enumerable.Range(0, 5))
        foreach (int xCount in Enumerable.Range(1, 3)) {
            var numeric = Numeric(funding, Enumerable.Repeat("{X}", xCount).Append("{U}").ToArray()) with {
                Costs = [new(ActionCostKind.Mana, generic, false, "") {
                    ManaSymbols = Enumerable.Repeat("{X}", xCount).Append("{U}").ToImmutableArray()
                }]
            };
            int? expected = null;
            for (int x = 0; x <= 6; x++) {
                ManaInvestmentBill.TryCreate(numeric.Costs, x, 0, out var symbols, out int bill, out _);
                if (ManaFundingPlanner.Evaluate(funding, symbols, bill).Status == ManaFundingStatus.Funded) expected = x;
            }
            check(ManaMaximumPlanner.ForX(numeric).Value == expected,
                "Maximum X agrees with exhaustive exact-bill assignments: generic=" + generic + "; repeats=" + xCount);
        }
    }
    private static ManaFundingContext Funding(params ManaFundingSource[] sources) => new(SemanticKnowledge.Known, ImmutableDictionary<string, int>.Empty, sources.ToImmutableArray());
    private static ManaFundingSource Source(string id, params (string Color, int Amount)[] output) => new(id, [Route(output)]);
    private static ManaFundingRoute Route(params (string Color, int Amount)[] output) => new([new(ActionCostKind.Tap, 1, true, "")],
        new(SemanticKnowledge.Known, [new(output.ToImmutableDictionary(pair => pair.Color, pair => pair.Amount))]), SemanticKnowledge.Known);
    private static NumericDecision Numeric(ManaFundingContext funding, params string[] symbols) => new(NumericDecisionPurpose.AnnounceX, "spell",
        [new(ActionCostKind.Mana, 0, false, "") { ManaSymbols = symbols.ToImmutableArray() }], SemanticKnowledge.Known, funding);
}
