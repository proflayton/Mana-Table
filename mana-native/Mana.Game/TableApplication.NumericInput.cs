using Mana.Contracts;
using Mana.Table.Interaction;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Keys = Microsoft.Xna.Framework.Input.Keys;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Mana.Table;

internal sealed partial class TableApplication
{
    private void BeginAllocationInput(int index)
    {
        if (match == null || !decisions.BeginAllocationInput(match, index)) return;
        textFocus = true; decisions.Filtering = false;
    }

    private void EndNumericInput(bool cancel = false)
    {
        if (decisions.Allocation != null) decisions.EndAllocationInput(cancel);
        else if (cancel) decisions.NumericInput?.Cancel();
        textFocus = false;
    }

    private bool NumericInputKeys(KeyboardState keys)
    {
        if (!textFocus || decisions.Filtering || decisions.NumericInput is not { } input || busy || match == null) return false;
        bool Pressed(Keys key) => keys.IsKeyDown(key) && previousKeys.IsKeyUp(key);
        bool control = keys.IsKeyDown(Keys.LeftControl) || keys.IsKeyDown(Keys.RightControl);
        bool shift = keys.IsKeyDown(Keys.LeftShift) || keys.IsKeyDown(Keys.RightShift);
        if (control && Pressed(Keys.A)) input.SelectAll();
        if (control && Pressed(Keys.V) && Clipboard.ContainsText()) {
            input.Insert(Clipboard.GetText().Trim()); decisions.UpdateAllocationInput();
        }
        if (Pressed(Keys.Delete)) { input.Delete(); decisions.UpdateAllocationInput(); }
        if (Pressed(Keys.Left)) input.Move(input.SelectionLength > 0 && !shift ? input.SelectionStart : input.Caret - 1, shift);
        if (Pressed(Keys.Right)) input.Move(input.SelectionLength > 0 && !shift ? input.SelectionStart + input.SelectionLength : input.Caret + 1, shift);
        if (Pressed(Keys.Home)) input.Move(0, shift);
        if (Pressed(Keys.End)) input.Move(input.Text.Length, shift);
        if (Pressed(Keys.Escape)) { EndNumericInput(true); return true; }
        if (Pressed(Keys.Tab) && decisions.Allocation is { Input: { } allocation } draft) {
            if (decisions.AllocationInputValid) {
                int next = (allocation.Index + (shift ? -1 : 1) + draft.Amounts.Length) % draft.Amounts.Length;
                draft.Inspection = null;
                decisions.Page = next / 6; BeginAllocationInput(next);
            }
            return true;
        }
        if (Pressed(Keys.Enter)) {
            if (decisions.Allocation != null) {
                if (decisions.AllocationInputValid) EndNumericInput();
            } else if (DecisionCommands.Value(match, decisions.Input) is { } reply) {
                textFocus = false; Send(reply);
            }
            return true;
        }
        return false;
    }

    private void DrawNumericInput(string id, string value, IntegerInput? input, Rectangle bounds, UiIntent intent, bool accent = false)
    {
        bool focused = !busy && textFocus && input != null && ReferenceEquals(input, decisions.NumericInput);
        string text = input?.Text ?? value;
        string display = text.Length == 0 && !focused ? "Click here and type..." : text;
        Button(id, "", bounds, intent, !busy, focused || accent);
        float font = .76f;
        while (font > .4f && canvas.TextWidth(display, font) > bounds.Width - 14) font -= .02f;
        int width = canvas.TextWidth(text, font), x = bounds.Center.X - width / 2;
        var content = new Rectangle(x, bounds.Y + 5, Math.Max(1, width), bounds.Height - 10);
        if (focused && input!.SelectionLength > 0) {
            int start = canvas.TextWidth(text[..input.SelectionStart], font);
            int selected = canvas.TextWidth(text.Substring(input.SelectionStart, input.SelectionLength), font);
            canvas.Fill(new(x + start, content.Y, selected, content.Height), Blue * .42f);
        }
        canvas.CenterText(display, bounds, Ink, font);
        if (focused && input!.SelectionLength == 0 && (int)(now * 2) % 2 == 0) {
            int caret = x + canvas.TextWidth(text[..input.Caret], font);
            canvas.Line(new(caret, content.Top + 2), new(caret, content.Bottom - 2), Ink);
        }
    }
}
