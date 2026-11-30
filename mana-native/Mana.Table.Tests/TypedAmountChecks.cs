using System.Collections.Immutable;
using Mana.Contracts;
using Mana.Magic;
using Mana.Renderer;
using Mana.Table.Presentation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Point = Microsoft.Xna.Framework.Point;
using Keys = Microsoft.Xna.Framework.Input.Keys;
using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;

namespace Mana.Table;

internal static class TypedAmountChecks
{
    internal static void Run(string profile, Action<bool, string> check)
    {
        foreach (var size in new[] { new Point(1000, 740), new Point(1540, 980) })
        foreach (float scale in new[] { 1f, 1.3f }) Journey(profile, size, scale, check);
    }

    internal static GameSnapshot State()
    {
        Card Creature(string id, string name, int power, int toughness, int counters = 0, int damage = 0) => new() {
            Key = id, VisualId = id, CombatId = id, Name = name, Type = "Creature", Power = power, Toughness = toughness,
            Counters = counters > 0 ? ImmutableDictionary<string, int>.Empty.Add("+1/+1", counters) : ImmutableDictionary<string, int>.Empty,
            Damage = damage, States = [new("lifelink", "Lifelink", "ability", null, null, "", "lifelink")] };
        var source = Creature("lathiel", "Lathiel, the Bounteous Dawn", 2, 2);
        var cards = new[] { Creature("unicorn", "Celestial Unicorn", 252, 251, 249, 4),
            Creature("envoy", "Envoy of the Ancestors", 131, 132, 129, 2), Creature("mare", "Splendor Mare", 369, 369, 366) };
        var state = PresentationSmoke.Example();
        return state with { Id = "typed-amounts", Stack = [], Combat = null, DecisionOwnerId = 0, PriorityPlayerId = null,
            Players = state.Players.Select(player => player with { Zones = [
                new("Battlefield", player.Id == 0 ? 4 : 0, player.Id == 0 ? [source, .. cards] : [], null),
                new("Hand", 0, [], null), new("Library", 80, [], null), new("Graveyard", 0, [], null), new("Exile", 0, [], null), new("Command", 0, [], null)
            ] }).ToImmutableArray(),
            Decision = new("typed-counters", new(Title: "Assign counters", Message: "Assign 379 counters",
                Source: new(Card: source, CardId: source.VisualId, ControllerId: 0, Zone: "Battlefield")),
                new AllocationPayload(379, AllocationKind.Generic, "counters", false, cards.Select((card, index) =>
                    new AllocationRecipient(index, "recipient-" + index, card.Name, card, card.VisualId, null, 0, 0, 0, 379)).ToImmutableArray())) };
    }

    private static void Journey(string profile, Point size, float scale, Action<bool, string> check)
    {
        string path = Path.Combine(profile, "typed-amounts-" + size.X + "-" + scale); Directory.CreateDirectory(path);
        new PlayPreferences { Automatic = false, ReducedMotion = true, Sounds = false, TextScale = scale }.Save(path);
        var engine = new InteractionScenarioEngine(); engine.Present(State());
        using var run = new PresentationRun(TestTableServices.For(engine), path, engine.State, size);
        PresentationFrame frame = null!;
        Point pointer = new(-100, -100);
        void Tick(Keys? key = null, bool control = false, bool shift = false, ButtonState left = ButtonState.Released) {
            var physical = RenderViewport.Fit(size, run.View.DesignHeight).ToPhysical(pointer.ToVector2());
            var keys = new List<Keys>(); if (key is { } pressed) keys.Add(pressed);
            if (control) keys.Add(Keys.LeftControl); if (shift) keys.Add(Keys.LeftShift);
            frame = run.Tick(TimeSpan.FromSeconds(.05), new((int)physical.X, (int)physical.Y, 0, left, default, default, default, default), new(keys.ToArray()));
        }
        void Key(Keys key, bool control = false, bool shift = false) { Tick(key, control, shift); Tick(); }
        void Click(string id) { pointer = frame.Hits.Single(hit => hit.Id == id).Bounds.Center; Tick(left: ButtonState.Pressed); Tick(); Tick(); }
        void Type(string text) { run.View.TypeText(text); Tick(); }
        bool Has(string id) => frame.Hits.Any(hit => hit.Id == id);
        string Text() => string.Join(" ", frame.Observe().Text.Select(item => item.Value));
        void Check(bool passed, string description) => check(passed, size.X + "px / " + scale + ": " + description);
        void Present(GameSnapshot state) { engine.Present(state); run.QueueObservation(engine.State); Tick(); Tick(); }
        Tick(); Tick();
        Click("alloc-set:0");
        Check(run.View.AllocationDetail == null && Has("alloc-set:1") && Has("alloc-set:2"),
            "clicking a counter amount edits the actual row while keeping every recipient and total visible");
        Type("100"); Key(Keys.Tab); Type("100"); Key(Keys.Tab); Type("163");
        Check(run.View.AllocationAmounts.SequenceEqual([100, 100, 163]) && Text().Contains("363 assigned")
                && Text().Contains("16 remaining") && engine.Replies.Count == 0,
            "typing replaces each selected value and updates the 379-counter assignment totals without submitting");
        Key(Keys.Enter);
        Click("alloc-set:2"); Type("380"); Key(Keys.Enter);
        Check(!Has("allocate") && Text().Contains("Enter a whole number") && engine.Replies.Count == 0,
            "an out-of-range field cannot confirm or submit through Enter");
        Tick(left: ButtonState.Pressed); Tick(Keys.Escape); Tick();
        Check(run.View.AllocationAmounts.SequenceEqual([100, 100, 163]) && Has("alloc-set:0")
                && frame.Hits.Single(hit => hit.Id == "alloc-set:2").Bounds.Width == 97,
            "Escape restores the field's original assignment and keeps the required prompt open");
        Click("alloc-set:2"); Type("1"); run.QueueObservation(engine.State); Tick(); Type("63");
        Check(run.View.AllocationAmounts[2] == 163, "an unchanged observation retains the partially typed field and caret");
        Key(Keys.A, control: true); Type("179");
        Check(run.View.AllocationAmounts.SequenceEqual([100, 100, 179]) && Has("allocate") && engine.Replies.Count == 0,
            "Ctrl+A replaces the whole amount and enables confirmation only when the total is legal");
        Key(Keys.Tab, shift: true); Type("99"); Key(Keys.Escape);
        Check(run.View.AllocationAmounts.SequenceEqual([100, 100, 179]), "Shift+Tab goes to the previous recipient and Escape restores that recipient alone");
        var expected = run.View.Match!;
        Click("allocate");
        for (int index = 0; index < 50 && engine.Replies.Count == 0; index++) { Tick(); Thread.Yield(); }
        Check(engine.Replies is [AllocateAmounts allocation] && allocation.Amounts.SequenceEqual([100, 100, 179])
                && allocation.GameId == expected.Id && allocation.DecisionId == expected.Decision!.Id,
            "Confirm sends one allocation in original recipient order with the exact current decision scope");

        Present(State()); Click("alloc-set:0"); Type("200");
        Present(State() with { Decision = State().Decision! with { Payload = new AllocationPayload(5, AllocationKind.Combat, "combat damage", false, [
            new(0, "blocker", "Blocker", null, "", null, 1, 1, 0, 5, 2),
            new(1, "defender", "Opponent", null, "", 1, 1, 1, 0, 5, null, true) ]) } });
        Type("9"); Key(Keys.Enter);
        Check(run.View.AllocationAmounts.SequenceEqual([0, 0]) && engine.Replies.Count == 1,
            "a replaced prompt revokes numeric focus and cannot consume late text or Enter");
        Click("alloc-set:1"); Type("5"); Key(Keys.Enter);
        Check(!Has("allocate") && run.View.AllocationProblem?.Contains("before the defender") == true,
            "typed combat damage preserves the engine's blocker-before-defender constraint");
        Click("alloc-set:0"); Type("2"); Key(Keys.Enter); Click("alloc-set:1"); Type("3"); Key(Keys.Enter);
        Check(Has("allocate"), "typing a legal combat split enables the same existing confirmation");

        Present(State() with { Decision = new("seven-recipients", new(Title: "Assign counters"), new AllocationPayload(379,
            AllocationKind.Generic, "counters", false, Enumerable.Range(0, 7).Select(index =>
                new AllocationRecipient(index, "slot-" + index, "Recipient " + (index + 1), null, "", null, 0, 0, 0, 379)).ToImmutableArray())) });
        Click("alloc-set:5"); Type("1"); Key(Keys.Tab); Type("2");
        Check(Has("alloc-set:6") && run.View.AllocationAmounts[5] == 1 && run.View.AllocationAmounts[6] == 2,
            "Tab crosses the recipient-page boundary without losing either assignment");
        Key(Keys.Tab, shift: true);
        Check(Has("alloc-set:5") && !Has("alloc-set:6"), "Shift+Tab returns to the previous page's amount field");

        Present(State() with { Decision = new("choose-x", new(Title: "Choose X"), new NumberPayload("28", new(0, int.MaxValue))) });
        engine.ReplyOverride = command => {
            if (!GameCommandPermissions.Allows(engine.State, command)) throw new InvalidOperationException("The numeric fixture rejected an unoffered value.");
            engine.Replies.Add(command); return Task.CompletedTask;
        };
        Click("text-input"); Type("2147483648"); Key(Keys.Enter);
        Check(!Has("value") && engine.Replies.Count == 1, "an overflowing integer stays unsubmitted instead of truncating or clamping");
        Key(Keys.Escape); Click("text-input"); Type("379"); Key(Keys.Enter);
        for (int index = 0; index < 50 && engine.Replies.Count < 2; index++) { Tick(); Thread.Yield(); }
        Check(engine.Replies.Count == 2 && engine.Replies[1] is ChooseNumber { Value: 379 },
            "X and other number choices share replacement typing and Enter submits the chosen legal number");
        Present(State() with { Decision = new("signed-number", new(Title: "Choose a number"), new NumberPayload("0", new(-500, 500))) });
        Click("text-input"); Type("-12"); Key(Keys.Enter);
        for (int index = 0; index < 50 && engine.Replies.Count < 3; index++) { Tick(); Thread.Yield(); }
        Check(engine.Replies.Count == 3 && engine.Replies[2] is ChooseNumber { Value: -12 },
            "signed whole numbers remain available when the engine's range allows them");
    }
}
