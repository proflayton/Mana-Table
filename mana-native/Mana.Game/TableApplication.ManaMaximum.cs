using Mana.Contracts;
using Mana.Magic;
using Mana.Planning;
using Microsoft.Xna.Framework;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Mana.Table;

internal sealed partial class TableApplication
{
    internal sealed record ManaMaximumPaint(string Available, string? MaximumX, Rectangle Bounds, int? X);
    private ManaFundingContext? maximumFunding;
    private string? maximumReservedSource;
    private ManaMaximum? maximumAvailable;
    private NumericDecision? maximumNumeric;
    private NumberRange? maximumRange;
    private ManaMaximum? maximumX;
    private ManaMaximumPaint? manaMaximumPaint;

    private ManaMaximum? AvailableMana(ManaFundingContext? funding, string? reserved = null)
    {
        if (funding == null) return null;
        if (!ReferenceEquals(maximumFunding, funding) || maximumReservedSource != reserved) {
            maximumFunding = funding; maximumReservedSource = reserved;
            maximumAvailable = ManaMaximumPlanner.Available(funding, reserved);
        }
        return maximumAvailable;
    }

    private static string AvailableManaCaption(ManaMaximum? maximum, bool floating = true)
        => maximum?.Value is not { } value ? "Mana estimate unavailable"
            : "Mana available: " + value + (maximum.Exact ? "" : "+")
                + (floating && maximum.Floating > 0 ? " (" + maximum.Floating + " floating)" : "");

    private void DrawNumericManaMaximum(NumberPayload number)
    {
        manaMaximumPaint = null;
        if (number.ManaInvestment is not { Purpose: NumericDecisionPurpose.AnnounceX } numeric || session.NeedsRecovery) return;
        if (!ReferenceEquals(maximumNumeric, numeric) || maximumRange != number.Range) {
            maximumNumeric = numeric; maximumRange = number.Range;
            maximumX = ManaMaximumPlanner.ForX(numeric, number.Range);
        }
        string available = AvailableManaCaption(AvailableMana(numeric.Funding,
            ManaCostPresentation.ReservedSource(numeric.Costs, numeric.SourceCardId)));
        string caption = maximumX?.Value is { } value ? (maximumX.Exact ? "Max X: " : "Estimated max X: ") + value
            : "Max X needs manual checking";
        canvas.Text(available + "   ·   " + caption, 230, 350, Gold, .82f, 1100, 1);
        canvas.Text(maximumX?.Exact == true ? "Includes the fixed mana cost and every X in the cost."
            : "Other sources or cost changes may affect this estimate. A + means additional mana may be available.",
            231, 378, Muted, .65f, 1100, 1);
        manaMaximumPaint = new(available, caption, new(228, 346, 1127, 64), maximumX?.Value);
    }
}
