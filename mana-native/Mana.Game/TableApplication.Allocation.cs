using Mana.Contracts;
using Mana.Magic;
using Mana.Renderer;
using Mana.Table.Interaction;
using Microsoft.Xna.Framework;
using Color = Microsoft.Xna.Framework.Color;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Mana.Table;

internal sealed partial class TableApplication
{
    private void CloseAllocationDetail()
    {
        if (decisions.Allocation is { } allocation) allocation.Inspection = null;
        textFocus = false;
    }

    private void OpenAllocationSource()
    {
        if (decisions.Allocation is not { } allocation || match?.Decision is not { } decision) return;
        allocation.Inspection = new AllocationSourceInspection(decision.Context.Source?.CardId ?? "");
        textFocus = false;
    }

    private void OpenAllocationRecipient(int index)
    {
        if (decisions.Allocation is not { } allocation || index < 0 || index >= allocation.Payload.Recipients.Length) return;
        allocation.Inspection = new AllocationRecipientInspection(index, allocation.Payload.Recipients[index].Id);
        textFocus = false; decisions.Filtering = false;
    }

    private bool InspectAllocationAtPointer()
    {
        if (!DecisionModal || match?.Decision?.Payload is not AllocationPayload) return false;
        if (HitAt(pointer) is { } hit && CurrentHit(hit)) {
            if (hit.Intent is MatchIntent.OpenAllocationSource) { OpenAllocationSource(); return true; }
            if (hit.Intent is MatchIntent.OpenAllocationRecipient open) { OpenAllocationRecipient(open.Index); return true; }
        }
        return false;
    }

    private void DrawAllocation(GameSnapshot state, AllocationPayload d, DecisionContext context)
    {
        if (decisions.Allocation?.Inspection is { } inspection) {
            DrawAllocationDetail(state, d, context, inspection); return;
        }
        string unit = AllocationGuide.Unit(d);
        ModalFrame(context.Title.Length > 0 ? context.Title : "Assign " + unit, new MatchIntent.ViewBattlefield(), "View battlefield", 790);
        DrawAllocationHeader(state, d, context);
        const int capacity = 6;
        int page = Math.Clamp(decisions.Page, 0, Math.Max(0, (d.Recipients.Length - 1) / capacity));
        for (int slot = 0; slot < capacity; slot++) {
            int index = page * capacity + slot;
            if (index >= d.Recipients.Length) break;
            DrawAllocationRecipient(state, d, context, index, 201 + slot % 2 * 606, 331 + slot / 2 * 150);
        }
        if (d.Recipients.Length == 0) canvas.Text("The engine has not supplied any recipients.", 220, 400, Muted, .9f, 1130, 2);
        canvas.Line(new(201, 788), new(1398, 788), Muted * .25f);
        string? problem = AllocationGuide.Problem(d, decisions.Allocations);
        if (!decisions.AllocationInputValid && decisions.Allocation?.Input is { } input)
            problem = $"Enter a whole number from {AllocationGuide.Minimum(d, input.Index)} to {AllocationGuide.Maximum(d, input.Index)}.";
        string hint = decisions.Allocation?.Input != null ? "Enter applies · Tab next · Esc cancels." : "Click an amount to type.";
        canvas.Text((problem ?? "All assigned. Confirm when you are ready.") + "  " + hint, 204, 795,
            problem == null ? ActionAccent : Gold, .67f, 1180, 2, true);
        Button("alloc-prev", "‹", 202, 834, 44, new MatchIntent.SetPage(MatchPage.Choice, page - 1), page > 0, height: 34);
        Button("alloc-next", "›", 255, 834, 44, new MatchIntent.SetPage(MatchPage.Choice, page + 1), (page + 1) * capacity < d.Recipients.Length, height: 34);
        canvas.Text($"{page + 1} / {Math.Max(1, (d.Recipients.Length + capacity - 1) / capacity)} · {d.Recipients.Length} recipients", 315, 842, Muted, .65f, 280, 1);
        Button("alloc-reset", "Reset", 602, 834, 100, new MatchIntent.ResetAllocation(), !busy, height: 34);
        if (d.MaySkip) Button("skip", "Assign later", 716, 834, 170, new MatchIntent.SubmitCommand(new SkipAllocation(state.Id, state.Decision!.Id)), !busy, height: 34);
        Button("allocate", "Confirm assignment", 1090, 834, 307, new MatchIntent.ConfirmAllocation(), !busy && problem == null, true, 37);
    }

    private void DrawAllocationHeader(GameSnapshot state, AllocationPayload d, DecisionContext context)
    {
        var source = CardViews.Source(state, state.Decision!);
        if (source != null) {
            var pose = new Pose(new(250, 242), new(83, 116));
            PaintInteractionCard(source, pose, false, false);
            AllocationArtHit("alloc-inspect-source", source, pose, new MatchIntent.OpenAllocationSource());
        } else {
            canvas.Panel(new(209, 184, 83, 116), Panel, Muted * .4f);
            canvas.CenterText("SOURCE", new(211, 225, 79, 35), Muted, .55f);
        }
        string seat = context.Source?.ControllerId is { } controller
            ? AllocationGuide.Seat(state, controller) : "";
        canvas.Text(source?.Name ?? "Allocation", 310, 185, Ink, .91f, 690, 1, true);
        canvas.Text(seat, 311, 214, Muted, .62f, 680, 1);
        string sourceState = string.Join(" · ", new[] {
            AllocationGuide.Stats(source), AllocationGuide.MarkedDamage(source), AllocationGuide.Counters(source), AllocationGuide.Abilities(source)
        }.Where(value => value.Length > 0));
        canvas.Text(sourceState, 311, 237, Gold, .69f, 685, 2, true);
        canvas.Text(context.Message, 311, 275, Muted, .64f, 685, 2);
        long total = AllocationGuide.Total(decisions.Allocations), remaining = d.Amount - total;
        canvas.Text("ASSIGN " + d.Amount + " " + AllocationGuide.Unit(d).ToUpperInvariant(), 1024, 185, Gold, .69f, 366, 2, true);
        canvas.Text(total + " assigned", 1024, 230, Ink, 1.12f, 366, 1, true);
        canvas.Text(remaining >= 0 ? remaining + " remaining" : -remaining + " over assigned", 1025, 266,
            remaining == 0 ? ActionAccent : remaining < 0 ? Red : Gold, .82f, 365, 1, true);
        if (d.Kind == AllocationKind.Combat && d.Recipients.Any(c => c.IsDefender) && d.Recipients.Any(c => c.Lethal.HasValue))
            canvas.Text("Assign required amounts to blockers before the defender.", 312, 305, Muted, .57f, 1060, 1);
        canvas.Line(new(202, 324), new(1398, 324), Muted * .25f);
    }

    private void DrawAllocationRecipient(GameSnapshot state, AllocationPayload d, DecisionContext context, int index, int x, int y)
    {
        var choice = d.Recipients[index];
        var card = CardViews.Recipient(state, choice);
        int value = decisions.Allocations[index], minimum = AllocationGuide.Minimum(d, index), maximum = AllocationGuide.Maximum(d, index);
        long remaining = d.Amount - AllocationGuide.Total(decisions.Allocations);
        canvas.Panel(new(x, y, 588, 143), value > 0 ? new Color(29, 47, 59) : Panel,
            value > 0 ? new Color(102, 139, 152) : new Color(68, 82, 98), 7);
        if (card != null) {
            var pose = new Pose(new(x + 52, y + 68), new(80, 112));
            PaintInteractionCard(card, pose, false, false);
            var caption = new Rectangle(x + 10, y + 123, 84, 16);
            AllocationArtHit("alloc-inspect:" + index, card, pose, new MatchIntent.OpenAllocationRecipient(index), caption);
            canvas.CenterText("Inspect", caption, Muted, .49f);
        } else {
            canvas.Panel(new(x + 12, y + 12, 80, 112), new(28, 40, 51), Muted * .35f, 5);
            var player = state.Players.FirstOrDefault(p => p.Id == choice.PlayerId);
            if (player == null) canvas.CenterText("AMOUNT", new(x + 16, y + 45, 72, 38), Muted, .56f, true);
            else {
                canvas.CenterText(player.Life.ToString(), new(x + 16, y + 37, 72, 39), Ink, 1.0f, true);
                canvas.CenterText("LIFE", new(x + 16, y + 78, 72, 21), Muted, .54f);
            }
        }
        canvas.Text((index + 1) + ". " + AllocationGuide.Name(choice, index), x + 106, y + 8, Ink, .78f, 465, 1, true);
        string seat = AllocationGuide.Seat(state, choice);
        canvas.Text(seat.Length == 0 ? choice.IsDefender ? "Defender" : "Recipient" : seat + (choice.IsDefender ? " · Defender" : ""), x + 107, y + 33, Muted, .58f, 460, 1);
        string stats = AllocationGuide.Stats(card);
        string marked = AllocationGuide.MarkedDamage(card);
        string stateLine = string.Join(" · ", new[] { stats.Length > 0 ? "Current " + stats : "", marked }.Where(value => value.Length > 0));
        if (stateLine.Length == 0) stateLine = card?.Type ?? (choice.PlayerId != null ? "Player" : AllocationGuide.Unit(d));
        canvas.Text(stateLine, x + 107, y + 52, Ink, .76f, 462, 1, true);
        canvas.Text(AllocationGuide.Counters(card), x + 107, y + 77, Gold, .61f, 462, 1);
        canvas.Text(AllocationGuide.Abilities(card), x + 107, y + 95, Muted, .61f, 462, 1);
        Button("alloc-fill:" + index, "Remaining", x + 106, y + 114, 117, new MatchIntent.AssignRemaining(index), !busy && remaining > 0 && value < maximum, height: 26);
        if (AllocationGuide.ThresholdLabel(d, choice).Length > 0 && choice.Lethal is { } required)
            Button("alloc-required:" + index, "Required " + required, x + 231, y + 114, 140,
                new MatchIntent.SetAllocation(index, required), !busy && required >= minimum && required <= maximum && value != required, height: 26);
        var editing = decisions.Allocation?.Input is { } active && active.Index == index ? active.Number : null;
        if (editing == null) Button("amount-less:" + index, "−", x + 385, y + 111, 39, new MatchIntent.AdjustAllocation(index, -1), !busy && value > minimum, height: 29);
        DrawNumericInput("alloc-set:" + index, value.ToString(), editing,
            new(x + (editing == null ? 430 : 385), y + 111, editing == null ? 97 : 187, 29), new MatchIntent.BeginAllocationInput(index), value > 0);
        if (editing == null) Button("amount-more:" + index, "+", x + 533, y + 111, 39, new MatchIntent.AdjustAllocation(index, 1), !busy && value < maximum && remaining > 0, height: 29);
    }

    private void AllocationArtHit(string id, Card card, Pose pose, UiIntent inspect, Rectangle? caption = null)
    {
        var bounds = caption is { } label ? Rectangle.Union(pose.Bounds, label) : pose.Bounds;
        bool Contains(Microsoft.Xna.Framework.Point point) => pose.Contains(point) || caption?.Contains(point) == true;
        if (Contains(pointer)) { hovered = card; canvas.CardFocus(pose, HoverAccent); }
        hits.Add(new(id, Scope, bounds, inspect, card, Shape: Contains));
    }

    private void DrawAllocationDetail(GameSnapshot state, AllocationPayload d, DecisionContext context, AllocationInspection inspection)
    {
        var recipient = inspection as AllocationRecipientInspection;
        int index = recipient?.Index ?? 0;
        AllocationRecipient? choice = recipient == null ? null : d.Recipients[index];
        Card? card = choice != null ? CardViews.Recipient(state, choice) : CardViews.Source(state, state.Decision!);
        string name = choice == null ? card?.Name ?? "Source" : AllocationGuide.Name(choice, index);
        ModalFrame(name, new MatchIntent.CloseAllocation(), "Back", 790);
        // Current characteristics use an exact engine occurrence link. Amounts,
        // thresholds and reply indexes remain on the original current prompt.
        if (card != null) PaintInteractionCard(card, new(new(432, 451), new(330, 462)), false, false);
        else canvas.Panel(new(267, 220, 330, 462), Panel, Muted * .4f);
        string seat = choice == null && context.Source?.ControllerId is { } controller
            ? AllocationGuide.Seat(state, controller) : choice == null ? "" : AllocationGuide.Seat(state, choice);
        canvas.Text((recipient == null ? "SOURCE" : "RECIPIENT " + (index + 1)) + (seat.Length > 0 ? " · " + seat : ""), 650, 188, Gold, .7f, 720, 1, true);
        canvas.Text(card?.Type ?? (choice?.PlayerId != null ? "Player" : "Allocation recipient"), 650, 221, Ink, .88f, 720, 2, true);
        canvas.Text(string.Join(" · ", new[] { AllocationGuide.Stats(card), AllocationGuide.MarkedDamage(card) }.Where(value => value.Length > 0)), 651, 275, Gold, 1.05f, 715, 2, true);
        canvas.Text(AllocationGuide.Counters(card), 651, 328, Ink, .75f, 714, 2);
        canvas.Text(AllocationGuide.Abilities(card), 651, 373, Muted, .75f, 714, 2);
        var pages = matchReadingPages; int page = Math.Clamp(inspection.RulesPage, 0, pages.Length - 1);
        canvas.Text(pages[page], 651, 423, Ink, .75f, 714, 8);
        if (pages.Length > 1) {
            Button("alloc-rules-prev", "Previous rules", 650, 628, 166, new MatchIntent.SetPage(MatchPage.AllocationRules, page - 1), page > 0, height: 32);
            Button("alloc-rules-next", "More rules", 830, 628, 166, new MatchIntent.SetPage(MatchPage.AllocationRules, page + 1), page + 1 < pages.Length, height: 32);
        }
        if (choice != null && recipient != null) {
            int minimum = AllocationGuide.Minimum(d, index), maximum = AllocationGuide.Maximum(d, index);
            string threshold = AllocationGuide.ThresholdLabel(d, choice);
            canvas.Text($"Assign {AllocationGuide.Unit(d)} · Range {minimum}–{maximum}" + (threshold.Length > 0 ? " · " + threshold : ""), 651, 683, Gold, .69f, 715, 2);
            var editing = decisions.Allocation?.Input is { } active && active.Index == index ? active.Number : null;
            DrawNumericInput("alloc-input", decisions.Allocations[index].ToString(), editing, new(651, 737, 265, 45), new MatchIntent.BeginAllocationInput(index));
            bool valid = decisions.AllocationInputValid;
            Button("alloc-apply", "Set amount", 932, 737, 206, new MatchIntent.ApplyAllocationInput(index), !busy && editing != null && valid, true, 45);
            if (editing != null && !valid) canvas.Text($"Enter a whole number from {minimum} to {maximum}.", 651, 792, Red, .68f, 714, 2);
            else canvas.Text($"Draft: {decisions.Allocations[index]} · {d.Amount - AllocationGuide.Total(decisions.Allocations)} remaining overall. The assignment is not submitted here.", 651, 792, Muted, .66f, 714, 2);
        }
        Button("alloc-back", "Back to assignment", 267, 818, 330, new MatchIntent.CloseAllocation(), accent: true, height: 43);
    }
}
