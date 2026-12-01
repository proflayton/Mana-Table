using System.Collections.Immutable;
using System.Text.Json;
using Mana.Contracts;
using Mana.Renderer;
using Mana.Scenarios;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;
using Point = Microsoft.Xna.Framework.Point;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Mana.Table;

internal static class ManaMaximumPresentationChecks
{
    internal static GameSnapshot Example()
    {
        var original = ManaPaymentScenario.Snapshot(0);
        var spell = original.Viewer!.Zone("Hand").Cards[0] with {
            Name = "Hydroid Krasis", ArtName = "Hydroid Krasis", Type = "Creature — Jellyfish Hydra Beast", ManaCost = "{X}{G}{U}", Text = "Flying, trample\nHydroid Krasis enters with X +1/+1 counters.", Power = 0, Toughness = 0
        };
        var pool = ImmutableDictionary<string, int>.Empty.Add("C", 2);
        var player = original.Viewer with { Mana = pool, Zones = original.Viewer.Zones.Select(zone => zone.Name switch {
            "Hand" => zone with { Cards = [spell], Count = 1 },
            "Battlefield" => zone with { Cards = zone.Cards.Select(card => card with { Tapped = false, Selectable = false }).ToImmutableArray() },
            _ => zone
        }).ToImmutableArray() };
        ManaFundingRoute Route(string color, int amount) => new([new(ActionCostKind.Tap, 1, true, "")],
            new(SemanticKnowledge.Known, [new(ImmutableDictionary<string, int>.Empty.Add(color, amount))]), SemanticKnowledge.Known);
        var funding = new ManaFundingContext(SemanticKnowledge.Unknown, pool, [
            new(ManaPaymentScenario.Ring, [Route("C", 2)]), new(ManaPaymentScenario.Dual, [Route("G", 1), Route("U", 1)]),
            new(ManaPaymentScenario.Plains, [Route("W", 1)]), new("mana-forest", [Route("G", 1)])
        ]);
        var numeric = new NumericDecision(NumericDecisionPurpose.AnnounceX, spell.VisualId,
            [new(ActionCostKind.Mana, 0, false, "") { ManaSymbols = ["{X}", "{G}", "{U}"] }], SemanticKnowledge.Unknown, funding);
        return original with { Id = "mana-maximum", Revision = 1, BoardRevision = 1, DecisionOwnerId = 0,
            Players = original.Players.Select(item => item.Id == 0 ? player : item).ToImmutableArray(),
            Decision = new("announce-x", new(Title: "Choose X", Message: "Choose the value of X for Hydroid Krasis.",
                Source: new(spell.VisualId, spell with { Key = "", Selectable = false }, 0, "Hand")),
                new NumberPayload("0", new(0, 20)) { ManaInvestment = numeric }) };
    }

    internal static void Run(string profile, Action<bool, string> check)
    {
        foreach (var viewport in new[] { new Point(1000, 740), new Point(1540, 980) }) {
            string directory = Path.Combine(profile, "mana-maximum-" + viewport.X); Directory.CreateDirectory(directory);
            new PlayPreferences { Automatic = false, ReducedMotion = true, Sounds = false, TextScale = 1.3f }.Save(directory);
            var engine = new InteractionScenarioEngine(); var initial = Example(); engine.Present(initial);
            using var run = new PresentationRun(TestTableServices.For(engine), directory, initial, viewport);
            void Tick() => run.Tick(TimeSpan.FromSeconds(1d / 60), new(20, 60, 0, default, default, default, default, default));
            Tick(); Tick(); Tick();
            var paint = run.View.ManaMaximum;
            check(paint is { X: 5 } && paint.Available.Contains("7+") && paint.MaximumX == "Estimated max X: 5"
                    && engine.Replies.Count == 0,
                "The current X field shows total mana and an estimated maximum after reserving green and blue, without choosing or spending: " + viewport);
            var metrics = new TextMetrics(); var input = run.Frame.Hits.Single(hit => hit.Id == "text-input").Bounds;
            var lines = run.Frame.Drawing.Commands.OfType<DrawCommand.Text>().Where(text => text.Y is 350 or 378).ToArray();
            check(lines.Length == 2 && lines.All(text => metrics.TextWidth(text.Value!, text.Size, text.Bold, run.Frame.Drawing.TextScale) <= text.Width
                    && text.Y + metrics.TextSize(text.Value!, text.Size, text.Width, text.MaxLines, text.Bold, run.Frame.Drawing.TextScale).Y <= input.Top),
                "Both complete estimate lines fit at 130% text and clear the numeric input: " + viewport);
            var point = RenderViewport.Fit(viewport, run.Frame.DesignHeight).ToPhysical(input.Center.ToVector2()).ToPoint();
            run.Tick(TimeSpan.FromSeconds(1d / 60), new(point.X, point.Y, 0, ButtonState.Pressed, default, default, default, default));
            run.Tick(TimeSpan.FromSeconds(1d / 60), new(point.X, point.Y, 0, ButtonState.Released, default, default, default, default));
            check(run.AcceptedHit == "text-input", "The existing X input receives the physical pointer gesture: " + viewport);
            run.View.TypeText("\b3"); Tick();
            var number = (NumberPayload)initial.Decision!.Payload; var numeric = number.ManaInvestment!;
            var reduced = initial with { Revision = 2, BoardRevision = 2, Decision = initial.Decision with {
                Payload = number with { ManaInvestment = numeric with { Funding = numeric.Funding with {
                    Sources = numeric.Funding.Sources.Where(source => source.SourceCardId != ManaPaymentScenario.Ring).ToImmutableArray()
                } } }
            } };
            run.QueueObservation(reduced); Tick(); Tick();
            check(run.View.ManaMaximum is { X: 3 } && run.Frame.Drawing.Commands.OfType<DrawCommand.CenterText>().Any(text => text.Value == "3" && input.Contains(text.Bounds))
                    && engine.Replies.Count == 0,
                "A current resource refresh lowers the estimate while preserving the player's unsubmitted X draft: " + viewport);
            run.QueueObservation(reduced with { Revision = 3, BoardRevision = 3,
                Decision = reduced.Decision! with { Payload = number with { ManaInvestment = null } } }); Tick();
            check(run.View.ManaMaximum == null && engine.Replies.Count == 0,
                "An ordinary number or legacy provider removes the mana estimate without inventing a command: " + viewport);
            var regular = ManaPaymentScenario.Snapshot(1);
            run.QueueObservation(regular with { Id = initial.Id, Revision = 4, BoardRevision = 4, DecisionOwnerId = 0,
                Decision = regular.Decision! with { Id = "regular-payment" } }); Tick(); Tick(); Tick();
            var bill = run.View.ManaJourney;
            check(bill is { Payment: true, AvailableMana: "Mana available: 4+" } && engine.Replies.Count == 0,
                "A regular payment also shows its current available total without spending or adding controls: " + viewport);
            var summary = run.Frame.Drawing.Commands.OfType<DrawCommand.Text>().Single(text => text.Value == bill!.AvailableMana);
            var advice = run.Frame.Drawing.Commands.OfType<DrawCommand.Text>().Single(text => text.Value == bill!.Advice);
            int Height(DrawCommand.Text text) => metrics.TextSize(text.Value!, text.Size, text.Width, text.MaxLines, text.Bold, run.Frame.Drawing.TextScale).Y;
            check(advice.Y + Height(advice) < summary.Y && summary.Y + Height(summary) < run.Frame.Hits.Single(hit => hit.Id == "mana-auto").Bounds.Top
                    && metrics.TextWidth(summary.Value!, summary.Size, summary.Bold, run.Frame.Drawing.TextScale) <= summary.Width,
                "The compact total clears its advice and Auto pay control at 130% text: " + viewport);
        }
    }

    internal static void Capture(string profile, Point? size)
    {
        Directory.CreateDirectory(profile);
        new PlayPreferences { Automatic = false, ReducedMotion = true, Sounds = false, TextScale = 1.3f }.Save(profile);
        var engine = new InteractionScenarioEngine(); engine.Present(Example());
        using var window = new TableWindow(TestTableServices.For(engine), profile, null, null, size,
            initialState: engine.State, artSource: new CardReadingArtFixture());
        window.Window.Position = new(-32000, -32000);
        window.Automation = new CaptureWindow(window.TestPort, engine);
        window.Run();
    }

    private sealed class CaptureWindow(TableWindow.Probe view, InteractionScenarioEngine engine) : ITableAutomation
    {
        private int phase;
        public string? ExpectedClick => null;
        public bool ClickAccepted { get; set; }
        public MouseState ReadMouse() => new(20, 60, 0, default, default, default, default, default);
        public void Frame(Texture2D surface) {
            if (view.Now > 20) throw new TimeoutException("The mana maximum capture did not become current.");
            if (view.Error.Length > 0) throw new InvalidOperationException(view.Error);
            if (!view.Loaded || view.Busy || view.Now < 1) return;
            if (phase == 0 && view.ManaMaximum != null) {
                if (engine.Replies.Count != 0) throw new InvalidOperationException("A read-only estimate sent an action.");
                view.CaptureSurface(Path.Combine(view.Profile, "mana-maximum.png"));
                view.CaptureWindow(Path.Combine(view.Profile, "mana-maximum-window.png"));
                File.WriteAllText(Path.Combine(view.Profile, "mana-maximum-capture.json"), JsonSerializer.Serialize(view.ManaMaximum));
                phase = 1;
            } else if (phase == 1 && File.Exists(Path.Combine(view.Profile, "mana-maximum-window.png"))) {
                engine.Present(ManaPaymentScenario.Snapshot(1)); view.Accept(engine.State); phase = 2;
            } else if (phase == 2 && view.ManaJourney is { Payment: true, AvailableMana: not null }) {
                if (engine.Replies.Count != 0) throw new InvalidOperationException("A payment summary sent an action.");
                view.CaptureWindow(Path.Combine(view.Profile, "mana-available-payment-window.png")); phase = 3;
            } else if (phase == 3 && File.Exists(Path.Combine(view.Profile, "mana-available-payment-window.png"))) view.Exit();
        }
    }
}
