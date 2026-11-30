using System.Text.Json;
using Mana.Contracts;
using Mana.Magic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Point = Microsoft.Xna.Framework.Point;

namespace Mana.Table;

// Authored visible results through the real GPU/artwork path, not a rules simulation.
internal static class MillAnimationCapture
{
    internal static void Run(string profile, Point? size, string? artCache, bool reduced)
    {
        Directory.CreateDirectory(profile);
        new PlayPreferences { Automatic = false, ReducedMotion = reduced, Sounds = false, TextScale = 1.3f }.Save(profile);
        var before = MillPresentationChecks.Before();
        var after = MillPresentationChecks.Milled(MillPresentationChecks.Milled(before), 2, 3, 4);
        var engine = new InteractionScenarioEngine(); engine.Present(before);
        using var source = new MagicArtSource(artCache ?? profile);
        using var window = new TableWindow(TestTableServices.For(engine), profile, null, null, size,
            initialState: before, artSource: source, enableLiveTableStudy: true);
        window.Window.Position = new(-32000, -32000);
        if (Control.FromHandle(window.Window.Handle) is Form form) {
            form.Enabled = false; form.ShowInTaskbar = false;
            form.Shown += (_, _) => form.Hide();
        }
        window.Automation = new Capture(window.TestPort, engine, after, reduced);
        window.Run();
    }

    private sealed class Capture(TableWindow.Probe view, InteractionScenarioEngine engine, GameSnapshot after, bool reduced) : ITableAutomation
    {
        private readonly DateTime deadline = DateTime.UtcNow.AddSeconds(90);
        private readonly double[] checkpoints = [.04, .24, .44, .68, .94, 1.6];
        private double started;
        private int stage = -1;
        public string? ExpectedClick => null;
        public bool ClickAccepted { get; set; }
        public MouseState ReadMouse() => new(-100, -100, 0, default, default, default, default, default);
        public KeyboardState? ReadKeyboard() => new KeyboardState();
        public void Frame(Texture2D surface)
        {
            if (stage == checkpoints.Length) { view.Exit(); return; }
            var required = after.Players.SelectMany(p => p.Zones).SelectMany(z => z.Cards).Where(c => !c.FaceDown).ToArray();
            if (stage < 0) {
                if (!view.Loaded || view.Frame?.Scene?.Seats.Count != 4 || view.PresentationTime < 2.2) return;
                var missing = required.Where(card => view.Art(card) == null).Select(card => card.Name).Distinct().ToArray();
                if (missing.Length > 0) {
                    if (DateTime.UtcNow >= deadline) throw new InvalidOperationException("Missing review artwork: " + string.Join(", ", missing));
                    return;
                }
                view.CaptureSurface(Path.Combine(view.Profile, "00-before.png"));
                engine.Present(after); view.Accept(engine.State);
                started = view.PresentationTime; stage = 0; return;
            }
            double elapsed = view.PresentationTime - started;
            if (elapsed < checkpoints[stage]) return;
            string name = $"{stage + 1:00}-mill-{checkpoints[stage]:0.00}";
            view.CaptureSurface(Path.Combine(view.Profile, name + ".png"));
            if (stage == 2) view.CaptureWindow(Path.Combine(view.Profile, "mill-animation-window.png"));
            File.WriteAllText(Path.Combine(view.Profile, name + ".json"), JsonSerializer.Serialize(new {
                elapsed, reducedMotion = reduced, realArtwork = true, completeArtwork = required.All(card => view.Art(card) != null),
                flights = view.MillFlights, source = "authored typed zone results; production composition and GPU; no rules simulation",
                humanReview = "pending", backgroundWindow = true, syntheticInputOnly = true
            }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            stage++;
        }
    }
}
