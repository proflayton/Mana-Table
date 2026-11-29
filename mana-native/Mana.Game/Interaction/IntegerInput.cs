using System.Globalization;

namespace Mana.Table.Interaction;

// Editing a draft never establishes a legal engine amount or submits a choice.
internal sealed class IntegerInput(string initial)
{
    internal string Text { get; private set; } = initial;
    internal int Caret { get; private set; } = initial.Length;
    private int anchor = initial.Length;
    private string original = initial;
    internal int SelectionStart => Math.Min(anchor, Caret);
    internal int SelectionLength => Math.Abs(anchor - Caret);
    internal bool TryValue(out int value) => int.TryParse(Text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);

    internal void Set(string text) { Text = text; anchor = Caret = text.Length; }
    internal void SelectAll() { anchor = 0; Caret = Text.Length; }
    internal void Begin() { original = Text; SelectAll(); }
    internal void Cancel() => Set(original);
    internal void Move(int position, bool extend = false) {
        Caret = Math.Clamp(position, 0, Text.Length);
        if (!extend) anchor = Caret;
    }
    internal bool Insert(string text)
    {
        string next = Text.Remove(SelectionStart, SelectionLength).Insert(SelectionStart, text);
        if (next.Length > 11 || next.Where((character, index) => character is not (>= '0' and <= '9')
            && !(index == 0 && character is '-' or '+')).Any()) return false;
        int position = SelectionStart + text.Length;
        Set(next); Move(position); return true;
    }
    internal void Backspace()
    {
        if (SelectionLength > 0) { Insert(""); return; }
        if (Caret == 0) return;
        int position = Caret - 1;
        Set(Text.Remove(position, 1)); Move(position);
    }
    internal void Delete()
    {
        if (SelectionLength > 0) { Insert(""); return; }
        if (Caret >= Text.Length) return;
        int position = Caret;
        Set(Text.Remove(position, 1)); Move(position);
    }
}
