using System.Collections.Immutable;
using Mana.Contracts;

namespace Mana.Planning;

// Shared nominal X expansion. It neither chooses X nor finalizes adjusted costs.
public static class ManaInvestmentBill
{
    public static bool TryCreate(ImmutableArray<ActionCost> allCosts, int x, int extraGeneric,
        out ImmutableArray<string> symbols, out int generic, out string reason)
    {
        if (x < 0 || extraGeneric < 0) throw new ArgumentOutOfRangeException(nameof(x));
        symbols = []; generic = 0; reason = "numeric-nonmana-cost-coupling";
        if (allCosts.IsDefault || allCosts.Count(cost => cost.Kind == ActionCostKind.Tap && cost.Amount > 0) > 1
            || allCosts.Any(cost => cost.Kind != ActionCostKind.Mana
                && !(cost.Kind == ActionCostKind.Tap && cost.FromSource && cost.Amount == 1)
                && !(cost.Kind != ActionCostKind.Other && cost.Amount == 0 && cost.ManaSymbols.IsEmpty))) return false;
        var costs = allCosts.Where(cost => cost.Kind == ActionCostKind.Mana).ToArray();
        if (costs.Any(cost => cost.Amount == null)) { reason = "numeric-cost-quantity-unknown"; return false; }
        long amount = extraGeneric + costs.Sum(cost => (long)cost.Amount!.Value);
        var remaining = ImmutableArray.CreateBuilder<string>();
        foreach (string symbol in costs.SelectMany(cost => cost.ManaSymbols)) {
            if (symbol.Trim('{', '}') == "X") amount += x;
            else remaining.Add(symbol);
        }
        if (amount > 1024) { reason = "mana-bill-bound"; return false; }
        symbols = remaining.ToImmutable(); generic = (int)amount; reason = ""; return true;
    }
}
