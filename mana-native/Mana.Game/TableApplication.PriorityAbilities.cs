using Mana.Contracts;
using Mana.Magic;
using Mana.Renderer;
using Mana.Table.Presentation;
using Microsoft.Xna.Framework;
using Color = Microsoft.Xna.Framework.Color;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Mana.Table;

internal sealed partial class TableApplication
{
    private string priorityAbilityId = "";
    private int priorityAbilityTextPage;
    private int priorityAbilityListPage;
    private Rectangle abilityPassingArea;

    private PriorityAbility[] PriorityAbilityOptions()
    {
        if (match is not { } state || state.Status is not ("playing" or "resolving") || state.Decision is { Payload: not PriorityPayload }) return [];
        return ((state.Decision?.Payload as PriorityPayload)?.Abilities ?? []).Concat(state.IgnoredPriorityAbilities)
            .Where(a => !string.IsNullOrWhiteSpace(a.Id)).DistinctBy(a => a.Id).ToArray();
    }

    private void SetAbilityAutoPass(PriorityAbility ability, bool ignored)
    {
        StopQuietPriority();
        if (match is not { } state || state.Status is not ("playing" or "resolving")) return;
        if (ignored) {
            if (state.Decision is not { Payload: PriorityPayload priority } prompt
                || !priority.Abilities.Any(a => a.Id == ability.Id)) return;
            Send(new IgnorePriorityAbility(state.Id, prompt.Id, ability.Id));
        } else {
            if (!state.IgnoredPriorityAbilities.Any(a => a.Id == ability.Id)) return;
            error = "";
            session.SubmitSetting(new(state.Id, ability.Id));
        }
        // Keep the list/reader available for consecutive preference changes.
        // Normal presentation reconciliation still retires vanished options.
    }

    private void PriorityAbilityButton(string id, string label, Rectangle bounds, UiIntent action, bool enabled = true, bool active = false)
    {
        PaintControlSurface(id, bounds, active ? new(29, 62, 70) : new(28, 39, 50),
            active ? Blue : new Color(73, 92, 106), enabled);
        canvas.CenterText(label, new(bounds.X + 12, bounds.Y, bounds.Width - 24, bounds.Height), enabled ? Ink : Muted, .76f, true);
        if (enabled) hits.Add(new(id, ScopeFor(action), bounds, action));
    }

    // Only the collapsed entry reserves table space. The explicitly opened
    // list owns overlay input; opening it never changes an engine preference.
    private static string AbilityPassingControlLabel(int count) => $"Auto · Stops · {count} ›";

    private Rectangle AbilityPassingControlBounds()
    {
        if (TableStudyEnabled) return abilityPassingArea;
        var abilities = PriorityAbilityOptions();
        if (match == null || abilities.Length == 0) return Rectangle.Empty;
        var priority = LocalTurnControls.PriorityArea;
        string label = AbilityPassingControlLabel(abilities.Length);
        int width = canvas.TextWidth(label, .76f, true) + 32;
        int height = Math.Max(40, canvas.TextSize(label, .76f, width - 24, 1, true).Y + 16);
        var area = new Rectangle(priority.Right - width, priority.Top - height - 8, width, height);
        return area;
    }

    private void PrepareAbilityPassingArea(IReadOnlyList<Rectangle> reserved)
    {
        var abilities = PriorityAbilityOptions();
        if (abilities.Length == 0) return;
        var priority = portraitPriorityPlan?.Area ?? LocalTurnControls.PriorityArea;
        string label = AbilityPassingControlLabel(abilities.Length);
        int width = canvas.TextWidth(label, .76f, true) + 32;
        int height = Math.Max(40, canvas.TextSize(label, .76f, width - 24, 1, true).Y + 16);
        abilityPassingArea = PlaceStudyHud(new(priority.Right - width, priority.Top - height - 12, width, height),
            reserved, new(12, 64, 1576, 696));
    }

    private void DrawPriorityAbilityControl(PriorityAbility[] abilities)
    {
        if (abilities.Length == 0 || AbilityPassingControlBounds() is not { IsEmpty: false } bounds) return;
        int ignored = abilities.Count(ability => ability.IgnoredUntilNextTurn);
        const string id = "ability-auto-pass-open";
        var action = new MatchIntent.OpenPriorityPassing();
        PriorityAbilityButton(id, AbilityPassingControlLabel(abilities.Length), bounds, action, active: ignored > 0);
        if (IsControlHovered(id))
            DrawTurnHint($"Skip a card or activation until your next turn · {ignored} skipped", bounds.Center.ToVector2());
    }

    private void DrawPriorityAbilityList()
    {
        var abilities = PriorityAbilityOptions();
        if (abilities.Length == 0) return;
        // Expand the workspace before splitting a large list. Complete names
        // and readable rules keep their size, including with enlarged text.
        (int Name, string Rules, string Status, int Height) Measure(PriorityAbility ability, int width) {
            int name = canvas.TextSize(ability.SourceName, .76f, width - 36, 80, true).Y;
            var pages = canvas.TextPages(ability.Text, .62f, width - 36, 220, 80);
            string rules = pages[0] + (pages.Length > 1 ? "\nRead complete text ›" : "");
            int body = canvas.TextSize(rules, .62f, width - 36, 80).Y;
            string status = (ability.IgnoredUntilNextTurn ? "Skipping until your next turn" : "Stops Auto") + " · Read ›";
            int statusHeight = canvas.TextSize(status, .62f, width - 36, 80, true).Y;
            return (name, rules, status, name + body + statusHeight + 96);
        }
        bool wide = abilities.Sum(ability => Measure(ability, 508).Height + 12) > 540;
        int width = wide ? 590 : 508, columns = wide ? 2 : 1;
        List<List<(PriorityAbility Ability, Rectangle Bounds, int Name, string Rules, string Status)>> pages = [[]];
        int column = 0, top = 0;
        foreach (var ability in abilities) {
            var measured = Measure(ability, width);
            if (top > 0 && top + measured.Height > 540) { column++; top = 0; }
            if (column == columns) { pages.Add([]); column = 0; }
            pages[^1].Add((ability, new(column * (width + 24), top, width, measured.Height), measured.Name, measured.Rules, measured.Status));
            top += measured.Height + 12;
        }
        int page = Math.Clamp(priorityAbilityListPage, 0, pages.Count - 1);
        Rectangle content;
        if (wide) {
            ModalFrame("Auto · Stops", new MatchIntent.CloseView(), "Back to table", 750);
            // The modal owns its empty body too, so no hidden table card can
            // receive a click. The backdrop is a deliberate collapse gesture.
            var close = hits.ToArray(); hits.Clear();
            var closeIntent = new MatchIntent.CloseView();
            hits.Add(new("ability-list-backdrop", ScopeFor(closeIntent), new(0, 60, 1600, 840), closeIntent, ShowPointer: false));
            hits.Add(new("ability-list-body", ScopeFor(closeIntent), new(166, 94, 1268, 750), new UiIntent.Block(closeIntent.ScopeKind), ShowPointer: false));
            foreach (var hit in close) hits.Add(hit);
            content = new(192, 226, 1204, 540);
        } else {
            int height = Math.Max(280, top + 190);
            var drawer = SystemDrawer("Auto · Stops", "ability-list-", new MatchIntent.CloseView(), height, "close-overlay");
            content = new(drawer.X + 28, drawer.Y + 132, 508, top);
        }
        int ignored = abilities.Count(ability => ability.IgnoredUntilNextTurn);
        string mode = !automatic ? "Auto off; skips paused" : held ? "Hold on; skips paused" : "Auto on";
        canvas.Text($"{mode} · {ignored} of {abilities.Length} skipping until your next turn",
            content.X, content.Y - 45, !automatic || held ? Gold : Blue, .6f, content.Width, 2, true);
        foreach (var row in pages[page]) {
            var bounds = row.Bounds; bounds.Offset(content.Location);
            var readingBounds = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height - 64);
            string id = "ability-read:" + row.Ability.Id;
            bool hover = IsControlHovered(id);
            if (hover) canvas.Rounded(readingBounds, new Color(35, 60, 69), 5);
            canvas.Text(row.Ability.SourceName, bounds.X + 14, bounds.Y + 9, Ink, .76f, bounds.Width - 36, 80, true);
            canvas.Text(row.Rules, bounds.X + 14, bounds.Y + row.Name + 17, Muted, .62f, bounds.Width - 36, 80);
            int statusHeight = canvas.TextSize(row.Status, .62f, bounds.Width - 36, 80, true).Y;
            canvas.Text(row.Status, bounds.X + 14, bounds.Bottom - 74 - statusHeight,
                row.Ability.IgnoredUntilNextTurn ? Blue : Gold, .62f, bounds.Width - 36, 80, true);
            canvas.Line(new(bounds.X + 14, bounds.Bottom), new(bounds.Right - 14, bounds.Bottom), Muted * .25f);
            var read = new MatchIntent.ReadPriorityAbility(row.Ability.Id);
            hits.Add(new(id, ScopeFor(read), readingBounds, read));
            // Reading and changing Auto are separate targets. The preference
            // uses only this exact entitled ability ID, never its source name.
            PriorityAbilityButton(row.Ability.IgnoredUntilNextTurn ? "ability-undo:" + row.Ability.Id : "ability-pass:" + row.Ability.Id,
                row.Ability.IgnoredUntilNextTurn ? "Stop for this play" : "Skip until next turn",
                new(bounds.X + 14, bounds.Bottom - 56, bounds.Width - 28, 42),
                new MatchIntent.SetPriorityAbility(row.Ability.Id, !row.Ability.IgnoredUntilNextTurn),
                row.Ability.IgnoredUntilNextTurn || !busy, row.Ability.IgnoredUntilNextTurn);
        }
        if (pages.Count > 1) {
            int y = content.Bottom + 12;
            MenuAction("ability-list-prev", "‹ Previous", new(content.X, y, 200, 44), new MatchIntent.SetPage(MatchPage.PriorityAbilities, page - 1), page > 0);
            canvas.CenterText($"{page + 1} / {pages.Count}", new(content.X + 208, y, 90, 44), Muted, .62f);
            MenuAction("ability-list-next", "More stops ›", new(content.Right - 300, y, 300, 44), new MatchIntent.SetPage(MatchPage.PriorityAbilities, page + 1), page + 1 < pages.Count);
        }
    }

    private void DrawAbilityAutoPass()
    {
        var abilities = PriorityAbilityOptions();
        if (abilities.Length == 0) return;
        int index = Array.FindIndex(abilities, ability => ability.Id == priorityAbilityId);
        if (index < 0) return;
        var ability = abilities[index];
        // A retained policy can have no current action handle. In that case the
        // disclosed name and rules remain useful, but no guessed face is shown.
        var card = ability.SourceCardKey.Length == 0 ? null
            : VisibleCards().FirstOrDefault(card => card.Key == ability.SourceCardKey && !card.FaceDown);

        hits.Clear(); hovered = null; ClearCardComposition();
        canvas.Fill(new(0, 60, 1600, 840), Color.Black * .4f);
        var panel = new Rectangle(400, 137, 1060, 661);
        var closeIntent = new MatchIntent.CloseView();
        hits.Add(new("ability-reader-backdrop", ScopeFor(closeIntent), new(0, 60, 1600, 840), closeIntent, ShowPointer: false));
        hits.Add(new("ability-reader-body", ScopeFor(closeIntent), panel, new UiIntent.Block(closeIntent.ScopeKind), ShowPointer: false));
        canvas.Panel(panel, new(17, 28, 35), Gold * .65f, 9);
        int closeWidth = Math.Max(196, canvas.TextWidth("Back to table", .76f) + 24);
        int listWidth = Math.Max(180, canvas.TextWidth("Back to list", .76f) + 24);
        int listX = 1434 - closeWidth - listWidth - 12;
        canvas.Text(ability.IsSpell ? "Auto · This card" : "Auto · This activation", 426, 160, Gold, .92f, listX - 442, 2, true);
        Button("ability-list-back", "Back to list", listX, 156, listWidth, new MatchIntent.OpenPriorityPassing(), height: 40);
        Button("close-overlay", "Back to table", 1434 - closeWidth, 156, closeWidth, new MatchIntent.CloseView(), height: 40);
        int nameHeight = canvas.TextSize(ability.SourceName, .96f, 1008, 80, true).Y;
        canvas.Text(ability.SourceName, 426, 218, Ink, .96f, 1008, 80, true);
        int contentTop = 232 + nameHeight;
        int rulesX = card == null ? 426 : 770;
        int rulesWidth = card == null ? 1008 : 664;
        if (card != null) {
            float height = Math.Min(432, 685 - contentTop);
            PaintInteractionCard(card, new(new(581, contentTop + height / 2), new(height / 1.4f, height)), false, false);
        }
        canvas.Text(ability.IgnoredUntilNextTurn ? "Skipping until your next turn" : ability.IsSpell ? "Auto stops for this card" : "Auto stops for this activation",
            rulesX, contentTop, ability.IgnoredUntilNextTurn ? Blue : Gold, .68f, rulesWidth, 2, true);
        int rulesTop = contentTop + 55;
        string policy = ability.IsSpell ? "All casting options for this copy, until your next turn. You can still cast it manually."
            : "Only this activation, until your next turn. You can still use it manually.";
        string mode = !automatic ? "Full control is on. Turn Auto on to use this preference."
            : held ? "Holding this turn. Release Hold to use this preference." : "Other available responses still stop Auto.";
        int modeTop = 723 - canvas.TextSize(mode, .6f, rulesWidth, 80).Y;
        int policyTop = modeTop - 10 - canvas.TextSize(policy, .6f, rulesWidth, 80).Y;
        int rulesBottom = policyTop - 14;
        int rulesHeight = Math.Max(80, rulesBottom - rulesTop);
        var text = canvas.TextPages(ability.Text, .83f, rulesWidth, rulesHeight, 80);
        if (text.Length > 1) text = canvas.TextPages(ability.Text, .83f, rulesWidth, Math.Max(40, rulesHeight - 46), 80);
        int page = Math.Clamp(priorityAbilityTextPage, 0, text.Length - 1);
        canvas.Text(text[page], rulesX, rulesTop, Ink, .83f, rulesWidth, 80);
        if (text.Length > 1) {
            int previousWidth = Math.Max(190, canvas.TextWidth("Previous text", .76f) + 24);
            int nextWidth = Math.Max(165, canvas.TextWidth("More text", .76f) + 24);
            Button("ability-text-prev", "Previous text", rulesX, rulesBottom - 34, previousWidth, new MatchIntent.SetPage(MatchPage.PriorityText, page - 1), page > 0, height: 34);
            Button("ability-text-next", "More text", rulesX + previousWidth + 12, rulesBottom - 34, nextWidth, new MatchIntent.SetPage(MatchPage.PriorityText, page + 1), page + 1 < text.Length, height: 34);
        }
        canvas.Text(policy, rulesX, policyTop, Muted, .6f, rulesWidth, 80);
        canvas.Text(mode, rulesX, modeTop, Muted, .6f, rulesWidth, 80);
        int actionX = abilities.Length > 1 ? 770 : rulesX;
        PriorityAbilityButton(ability.IgnoredUntilNextTurn ? "ability-undo:" + ability.Id : "ability-pass:" + ability.Id,
            ability.IgnoredUntilNextTurn ? "Stop for this play" : ability.IsSpell ? "Skip this card" : "Skip this activation", new(actionX, 735, 1434 - actionX, 48),
            new MatchIntent.SetPriorityAbility(ability.Id, !ability.IgnoredUntilNextTurn), ability.IgnoredUntilNextTurn || !busy, ability.IgnoredUntilNextTurn);
        if (abilities.Length > 1) {
            Button("ability-prev", "‹", 426, 735, 55, new MatchIntent.ReadPriorityAbility(abilities.ElementAtOrDefault(index - 1)?.Id ?? ""), index > 0, height: 48);
            canvas.CenterText($"{index + 1} / {abilities.Length} stops", new(491, 735, 203, 48), Muted, .62f);
            Button("ability-next", "›", 704, 735, 55, new MatchIntent.ReadPriorityAbility(abilities.ElementAtOrDefault(index + 1)?.Id ?? ""), index + 1 < abilities.Length, height: 48);
        }
    }
}
