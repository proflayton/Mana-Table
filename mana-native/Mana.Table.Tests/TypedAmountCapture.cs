using System.Text.Json;
using Mana.Contracts;
using Mana.Magic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Point = Microsoft.Xna.Framework.Point;
using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;

namespace Mana.Table;

internal static class TypedAmountCapture
{
    internal static void Run(string profile, Point? size, string? artCache, bool enlarged)
    {
        new PlayPreferences { Automatic = false, ReducedMotion = true, Sounds = false, TextScale = enlarged ? 1.3f : 1 }.Save(profile);
        var engine = new InteractionScenarioEngine(); engine.Present(TypedAmountChecks.State());
        using var source = new MagicArtSource(artCache ?? profile);
        using var window = new TableWindow(TestTableServices.For(engine), profile, null, null, size,
            initialState: engine.State, artSource: source, enableLiveTableStudy: true);
        window.Window.Position = new(-32000, -32000);
        if (Control.FromHandle(window.Window.Handle) is Form hidden) {
            hidden.Enabled = false; hidden.ShowInTaskbar = false; hidden.Shown += (_, _) => hidden.Hide();
        }
        window.Automation = new Capture(window.TestPort, engine);
        window.Run();
    }

    private sealed class Capture(TableWindow.Probe view, InteractionScenarioEngine engine) : ITableAutomation
    {
        private readonly DateTime deadline = DateTime.UtcNow.AddSeconds(60);
        private Point pointer = new(-100, -100);
        private int stage, mousePhase, afterClick;
        public string? ExpectedClick { get; private set; }
        public bool ClickAccepted { get; set; }
        public KeyboardState? ReadKeyboard() => new();
        public MouseState ReadMouse()
        {
            bool down = mousePhase == 1;
            if (mousePhase is 1 or 2) mousePhase++;
            return new(pointer.X, pointer.Y, 0, down ? ButtonState.Pressed : ButtonState.Released, default, default, default, default);
        }
        public void Frame(Texture2D surface)
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException("Typed allocation capture exceeded its deadline at stage " + stage);
            if (engine.Replies.Count != 0) throw new InvalidOperationException("The capture submitted an allocation while editing.");
            if (!view.Loaded || view.Frame == null || mousePhase is 1 or 2) return;
            if (mousePhase == 3) {
                if (!ClickAccepted) throw new InvalidOperationException("The amount field did not accept its pointer click.");
                mousePhase = 0; ExpectedClick = null; stage = afterClick;
                if (stage is >= 1 and <= 3) view.TypeText(stage == 3 ? "163" : "100");
                return;
            }
            var required = view.AllCards().Where(card => !card.FaceDown).ToArray();
            var missing = required.Where(card => view.Art(card) == null).Select(card => card.Name).Distinct().ToArray();
            if (missing.Length > 0) return;
            if (stage == 0) { Click("alloc-set:0", 1); return; }
            if (stage == 1 && view.AllocationAmounts[0] == 100) { Click("alloc-set:1", 2); return; }
            if (stage == 2 && view.AllocationAmounts[1] == 100) { Click("alloc-set:2", 3); return; }
            if (stage == 3 && view.AllocationAmounts[2] == 163) { Click("alloc-set:2", 4); return; }
            if (stage == 4) {
                Save("379-counters-editing"); view.TypeText("179"); stage = 5; return;
            }
            if (stage == 5 && view.AllocationAmounts.SequenceEqual([100, 100, 179]) && view.Hits.Any(hit => hit.Id == "allocate")) {
                Save("379-counters-ready"); stage = 6; return;
            }
            if (stage == 6) view.Exit();

            void Click(string id, int next)
            {
                var hit = view.Hits.Single(hit => hit.Id == id);
                pointer = SmokePointer.Hit(view, hit); ExpectedClick = id; ClickAccepted = false;
                afterClick = next; mousePhase = 1;
            }
            void Save(string name)
            {
                string path = Path.Combine(view.Profile, name);
                using (var file = File.Create(path + ".png")) surface.SaveAsPng(file, surface.Width, surface.Height);
                File.WriteAllText(path + ".json", JsonSerializer.Serialize(new {
                    completeArtwork = missing.Length == 0, missingArtwork = missing, replies = engine.Replies.Count,
                    amounts = view.AllocationAmounts, text = view.Frame.Observe().Text,
                    humanReview = "pending", scope = "Authored current projected-state scene through production application, pointer/text input and GPU; not a rules simulation."
                }));
            }
        }
    }
}
