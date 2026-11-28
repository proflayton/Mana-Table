using System.Collections.Immutable;
using Mana.Contracts;

namespace Mana.Planning;

public sealed record ManaMaximum(int? Value, bool Exact, bool Limited, int Floating, int WorkSpent);

/// <summary>Bounded read-only maxima over current funding facts. Incomplete
/// resources give a lower bound; nominal X costs give an estimate, never authority.</summary>
public static class ManaMaximumPlanner
{
    public static ManaMaximum Available(ManaFundingContext funding, string? reservedSource = null, int workLimit = 2048)
        => Find(funding, [], null, null, reservedSource, workLimit);

    public static ManaMaximum ForX(NumericDecision numeric, NumberRange? range = null, int workLimit = 4096)
    {
        if (numeric.Purpose != NumericDecisionPurpose.AnnounceX || numeric.ManaCostKnowledge == SemanticKnowledge.Unsupported
            || !numeric.Costs.Any(cost => cost.Kind == ActionCostKind.Mana && cost.ManaSymbols.Any(symbol => symbol.Trim('{', '}') == "X")))
            return new(null, false, false, 0, 0);
        string? reserved = numeric.Costs.Any(cost => cost.Kind == ActionCostKind.Tap && cost.FromSource && cost.Amount == 1)
            ? numeric.SourceCardId : null;
        return Find(numeric.Funding, numeric.Costs, range, numeric.ManaCostKnowledge, reserved, workLimit);
    }

    private static ManaMaximum Find(ManaFundingContext funding, ImmutableArray<ActionCost> costs, NumberRange? range,
        SemanticKnowledge? costKnowledge, string? reserved, int workLimit)
    {
        ArgumentNullException.ThrowIfNull(funding);
        if (workLimit <= 0) throw new ArgumentOutOfRangeException(nameof(workLimit));
        var work = new Work(workLimit);
        bool complete = funding.Knowledge == SemanticKnowledge.Known, limited = false, exhausted = false;
        if (funding.Knowledge == SemanticKnowledge.Unsupported) return Result(null);
        long ceiling = funding.Pool.Values.Sum(value => (long)value);
        foreach (var source in funding.Sources) {
            if (!work.TrySpend()) { limited = true; return Result(null); }
            if (source.SourceCardId == reserved) continue;
            long tap = 0, consume = 0, both = 0;
            foreach (var route in source.Routes) {
                if (!work.TrySpend()) { limited = true; return Result(null); }
                if (route.Eligibility != SemanticKnowledge.Known || route.Production.Knowledge != SemanticKnowledge.Known
                    || !ManaFundingPlanner.IsFiniteOneUse(route.Costs)) { complete = false; continue; }
                long output = route.Production.Alternatives.Max(alternative => alternative.Colors.Values.Sum(value => (long)value));
                if (output > 1024) { complete = false; continue; }
                bool taps = route.Costs.Any(cost => cost.Kind == ActionCostKind.Tap);
                bool consumes = route.Costs.Any(cost => cost.Kind == ActionCostKind.Sacrifice);
                if (taps && consumes) both = Math.Max(both, output);
                else if (consumes) consume = Math.Max(consume, output);
                else tap = Math.Max(tap, output);
            }
            ceiling += Math.Max(tap + consume, both);
        }
        limited = ceiling > 1024;
        int upper = (int)Math.Min(ceiling, 1024), minimum = Math.Max(0, range?.Min ?? 0);
        bool investment = costKnowledge.HasValue;
        if (investment) {
            if (!ManaInvestmentBill.TryCreate(costs, 0, 0, out var fixedSymbols, out int fixedGeneric, out _)) return Result(null);
            int count = costs.Where(cost => cost.Kind == ActionCostKind.Mana).SelectMany(cost => cost.ManaSymbols).Count(symbol => symbol.Trim('{', '}') == "X");
            if (count == 0) return Result(null);
            upper = Math.Min(range?.Max ?? int.MaxValue, Math.Max(0, (upper - fixedGeneric - fixedSymbols.Length) / count));
        }
        if (upper < minimum) return Result(null);
        int? best = null;
        // The ceiling succeeds in one assignment on ordinary boards. Search
        // only when colored requirements compete for flexible sources.
        if (Probe(upper)) return Result(upper);
        if (exhausted) return Result(best);
        int low = minimum, high = upper - 1;
        while (low <= high) {
            int value = low + (high - low) / 2;
            if (Probe(value)) low = value + 1; else high = value - 1;
            if (exhausted) break;
        }
        return Result(best);

        bool Probe(int value) {
            ImmutableArray<string> symbols = []; int generic = value;
            if (investment && !ManaInvestmentBill.TryCreate(costs, value, 0, out symbols, out generic, out _)) return false;
            var plan = ManaFundingPlanner.Evaluate(funding, symbols, generic, work, reserved);
            if (plan.Status == ManaFundingStatus.Funded) { best = Math.Max(best ?? value, value); return true; }
            if (plan.Status == ManaFundingStatus.BudgetExceeded) { limited = true; exhausted = true; }
            if (plan.Status == ManaFundingStatus.Unknown) complete = false;
            return false;
        }
        ManaMaximum Result(int? value) => new(value, value.HasValue && complete && !limited
                && (!costKnowledge.HasValue || costKnowledge == SemanticKnowledge.Known), limited,
            (int)Math.Min(funding.Pool.Values.Sum(amount => (long)amount), int.MaxValue), workLimit - work.Remaining);
    }

    private sealed class Work(int amount) : IManaPlanningWork
    {
        public int Remaining { get; private set; } = amount;
        public bool TrySpend(int units = 1) {
            if (units <= 0) throw new ArgumentOutOfRangeException(nameof(units));
            if (units > Remaining) return false;
            Remaining -= units; return true;
        }
    }
}
