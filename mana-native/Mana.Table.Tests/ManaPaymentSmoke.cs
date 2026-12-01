using System.Diagnostics;
using System.Collections.Immutable;
using System.Text.Json;
using Mana.Contracts;
using Mana.Magic;
using Mana.Planning;
using Mana.Scenarios;
using Mana.Table.Interaction;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;
using Point = Microsoft.Xna.Framework.Point;
using Keys = Microsoft.Xna.Framework.Input.Keys;

namespace Mana.Table;

// The window and graphics-free checks use the same real pointer journey over
// authored checkpoints. The Java tests independently establish payment rules.
internal sealed class ManaPaymentSmoke : ITableAutomation
{
    private readonly TableApplication.Probe view;
    private readonly TableWindow.Probe? window;
    private readonly ExperienceLabSession lab;
    private readonly Point viewport;
    private readonly bool fixtureArt;
    private string ArtworkSource => window == null ? "none" : fixtureArt ? nameof(CardReadingArtFixture) : nameof(MagicArtSource);
    private bool RealArtwork => window != null && !fixtureArt;
    private string ArtworkDescription => fixtureArt ? "deterministic fixture artwork (not printed-card legibility)" : "loaded Magic card artwork";
    private readonly Queue<(Func<bool>? Ready, Action Action)> steps = [];
    private readonly List<string> checks = [];
    private readonly List<object> observations = [];
    private readonly List<GameCommand> recordedReplies = [];
    private MouseState mouse;
    private double lastStep;
    private Mana.Renderer.Pose? initialRingPose;
    private TableHit? previousManaColor;
    private int beforeColorChoiceReplies;
    private bool finished;
    public string? ExpectedClick => null;
    public bool ClickAccepted { get; set; }
    public MouseState ReadMouse() => mouse;

    internal static void Run(string profile, Point? dimensions, bool fixtureArt = false)
    {
        var size = dimensions ?? new Point(1000, 740); Prepare(profile);
        foreach (var captureSize in new[] { new Point(1000, 740), new Point(1540, 980) })
            ManaMaximumPresentationChecks.Capture(Path.Combine(profile, "mana-maximum-" + captureSize.X), captureSize);
        ICardArtSource ArtSource() => fixtureArt ? new CardReadingArtFixture() : new MagicArtSource(profile);
        var completed = new List<string>();
        var lab = new ExperienceLabSession(ManaPaymentScenario.Id);
        var engine = new ExperienceLabEngine(lab);
        using (var app = new TableWindow(TestTableServices.For(engine), profile, null, null, size,
            initialState: lab.State, artSource: ArtSource(), enableLiveTableStudy: true)) {
            var driver = new ManaPaymentSmoke(app.TestPort, lab, size, app.TestPort, fixtureArt);
            app.Automation = driver;
            app.Run();
            if (!driver.finished) throw new InvalidOperationException("The mana pointer journey closed before completing its checks.");
            completed.AddRange(driver.checks);
        }
        foreach (float scale in new[] { 1f, 1.3f }) {
            string directory = Path.Combine(profile, "counted-outputs-" + (int)(scale * 100)); Prepare(directory);
            (PlayPreferences.Load(directory) with { TextScale = scale }).Save(directory);
            var counted = new InteractionScenarioEngine(); counted.Present(CountedSourceOutput(100, false));
            using var app = new TableWindow(TestTableServices.For(counted), directory, null, "controlled-frames", size,
                initialState: counted.State, artSource: ArtSource(), enableLiveTableStudy: true);
            var driver = new ManaPaymentSmoke(app.TestPort, new ExperienceLabSession(ManaPaymentScenario.Id), size, counted, fixtureArt);
            app.Automation = driver;
            app.Run();
            if (!driver.finished) throw new InvalidOperationException("The counted mana output capture closed before completing its checks.");
            completed.AddRange(driver.checks);
        }
        File.WriteAllText(Path.Combine(profile, "mana-payment-ci-results.json"), JsonSerializer.Serialize(
            completed.Select(description => new { description, passed = true, physicalWindow = true,
                realArtwork = !fixtureArt, artworkSource = fixtureArt ? nameof(CardReadingArtFixture) : nameof(MagicArtSource) }),
            new JsonSerializerOptions { WriteIndented = true }));
    }

    internal static void RunHeadless(string profile, Action<bool, string> check)
    {
        string directory = Path.Combine(profile, "mana-payment"); Prepare(directory);
        var lab = new ExperienceLabSession(ManaPaymentScenario.Id);
        var engine = new ExperienceLabEngine(lab);
        using var app = new TableApplication(TestTableServices.For(engine), directory, initialState: lab.State) { Automated = true };
        app.EnableLiveTableStudy(); app.Initialize();
        var driver = new ManaPaymentSmoke(app.TestPort, lab, new(1600, 900));
        var elapsed = Stopwatch.StartNew(); double seconds = 0;
        try {
            while (!driver.finished) {
                if (elapsed.Elapsed > TimeSpan.FromSeconds(35)) throw new TimeoutException("Mana card/source/payment pointer continuation did not finish.");
                seconds += 1.0 / 60;
                app.Update(new(TimeSpan.FromSeconds(seconds), TimeSpan.FromSeconds(1.0 / 60)), driver.ReadMouse(), new(), new(1600, 900));
                app.ReadPresentation(); driver.Advance(); Thread.Yield();
            }
            foreach (string description in driver.checks) check(true, description);
            CheckResponsePaymentChild(directory, check);
            CheckCountedBills(directory, check);
            CheckCountedSourceOutputs(directory, check);
            var child = ManaPaymentScenario.Snapshot(9);
            var options = (OptionsPayload)child.Decision!.Payload;
            var controls = new DecisionDockControlFacts { Automatic = false };
            check(DecisionDockPresentation.From(child, controls).RequiredSurface == DecisionRequiredSurface.Source
                && DecisionDockPresentation.From(child with { Decision = child.Decision with {
                    Payload = options with { ManaPaymentContext = null } } }, controls).RequiredSurface == DecisionRequiredSurface.Gallery,
                "Only an explicit owned payment context uses the source-orb surface; an ordinary same-symbol choice retains its general choice gallery");
            check(!GameCommandPermissions.Allows(child, new PayMana(child.Id, child.Decision.Id))
                && !GameCommandPermissions.Allows(child, new CancelPayment(child.Id, child.Decision.Id)),
                "A child's read-only original bill grants neither payment nor cancellation authority");
        } catch (Exception error) { driver.Save(error.ToString()); throw; }
    }

    private static void CheckResponsePaymentChild(string profile, Action<bool, string> check)
    {
        foreach (var size in new[] { new Point(1000, 740), new Point(1540, 980) }) {
            string directory = Path.Combine(profile, "response-child-" + size.X);
            Prepare(directory);
            var lab = new ExperienceLabSession(ManaPaymentScenario.Id); lab.Replay(8);
            var engine = new ExperienceLabEngine(lab);
            var response = new ResponsePaymentPort(engine);
            using var run = new PresentationRun(TestTableServices.For(engine) with { Match = response, SourceActions = response },
                directory, response.State, size);
            run.EnableLiveTableStudy();
            var view = run.View;
            Point pointer = new(20, 60);
            void Tick(ButtonState left = ButtonState.Released, bool frozen = false) {
                var physical = Mana.Renderer.RenderViewport.Fit(size, view.DesignHeight).ToPhysical(pointer.ToVector2());
                run.Tick(frozen ? TimeSpan.Zero : TimeSpan.FromSeconds(1d / 60),
                    new((int)MathF.Ceiling(physical.X), (int)MathF.Ceiling(physical.Y), 0,
                        left, default, default, default, default));
            }
            void Until(Func<bool> ready, string step) {
                var deadline = Stopwatch.StartNew();
                while (!ready() && deadline.Elapsed < TimeSpan.FromSeconds(5)) { Tick(); Thread.Yield(); }
                if (!ready()) throw new InvalidOperationException("Stack-response payment stopped at " + step + ": " + view.Error);
            }
            void Click(Point target) { pointer = target; Tick(ButtonState.Pressed); Tick(); }
            try {
                Tick(); Tick();
                Until(() => view.ManaJourney != null && !view.Busy && view.Frame!.Cards.Any(card => card.Id == ManaPaymentScenario.Temple), "parent bill");
                Click(view.DisplayedPose(ManaPaymentScenario.Temple)!.Value.Bounds.Center);
                Until(() => view.Hits.Any(hit => hit.Id == "read-card-action"), "current source action");
                Click(view.Hits.Single(hit => hit.Id == "read-card-action").Bounds.Center);
                Until(() => lab.StageIndex == 9 && !view.Busy && view.ManaColors.Count == 2
                    && view.Frame!.Cards.Any(card => card.Id == ManaPaymentScenario.Temple && !card.Focused
                        && Vector2.Distance(card.Display.Size, card.Rest.Size) < 1), "settled child choice");
                var first = view.Hits.Single(hit => hit.Id == "mana-color:11");
                long revision = view.Match!.Revision;
                var at = run.Elapsed;
                pointer = first.Bounds.Center;
                Tick(frozen: true); Tick(frozen: true);
                var hovered = view.Hits.Single(hit => hit.Id == first.Id);
                check(view.Match.Revision == revision && hovered.Scope == first.Scope && run.Elapsed == at
                        && hovered.Bounds == first.Bounds && view.HitAt(first.Bounds.Center)?.Id == first.Id
                        && lab.ManaPaymentReplies is [UseOfferedAction],
                    "A source-owned child choice above an opponent's pending spell keeps its first exposed target through same-time hover without submitting, moving or reacquiring it at " + size);
                // Keep the first exposed position through press and release.
                Tick(ButtonState.Pressed, frozen: true); Tick(frozen: true);
                Until(() => lab.StageIndex == 10 && !view.Busy, "exact red choice");
                check(lab.ManaPaymentReplies is [UseOfferedAction, ChooseOptions { Choices: [11] }]
                        && view.Match.Stack is [{ Id: "response-opponent-spell" }]
                        && !view.Activate(first),
                    "The original child target submits exactly offered red index11, preserves the unrelated stack occurrence and retires its old capability at " + size);
            } finally {
                File.WriteAllText(Path.Combine(directory, "response-child.json"), JsonSerializer.Serialize(new {
                    lab.StageIndex, elapsedTicks = run.ElapsedTicks, view.ManaJourney, colors = view.ManaColors,
                    replies = lab.ManaPaymentReplies.Select(reply => reply.GetType().Name), frame = view.Frame?.Observe(),
                    scope = "Authored instant-response payment through production source query, pointer and child-choice paths; not rules or human acceptance evidence"
                }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            }
        }
    }

    private sealed class ResponsePaymentPort(ExperienceLabEngine engine) : IMatchConnection, ISourceActions
    {
        internal GameSnapshot State {
            get {
                var current = engine.Session.State;
                Card Face(Card card) => card.VisualId != ManaPaymentScenario.ColorSpell ? card : card with {
                    Name = "Izzet Charm", ArtName = "Izzet Charm", Type = "Instant", Power = null, Toughness = null,
                    Text = "Counter target noncreature spell unless its controller pays {2}."
                };
                DecisionSource? Source(DecisionSource? source) => source == null ? null
                    : source with { Card = source.Card is { } card ? Face(card) : null };
                var decision = current.Decision! with { Context = current.Decision!.Context with { Source = Source(current.Decision.Context.Source) } };
                if (decision.Payload is OptionsPayload { ManaPaymentContext: { } payment } options)
                    decision = decision with { Payload = options with { ManaPaymentContext = payment with { Source = Source(payment.Source) } } };
                var opposing = new Card { VisualId = "response-opponent-card", Name = "Shock", ArtName = "Shock", Type = "Instant",
                    ManaCost = "{R}", Text = "Shock deals 2 damage to any target." };
                return current with { ActivePlayerId = 1, DecisionOwnerId = 0, PriorityPlayerId = 0,
                    Decision = decision, Stack = [new("Shock", opposing.Text, StackActionKind.Spell, opposing) {
                        Id = "response-opponent-spell", ControllerId = 1 }] };
            }
        }
        public Task<GameSnapshot?> ObserveAsync() => Task.FromResult<GameSnapshot?>(State);
        public Task ExecuteAsync(GameCommand command) => engine.ExecuteAsync(command);
        public Task ConcedeAsync(string gameId) => throw new NotSupportedException();
        public Task<SourceActionSet> SourceActionsAsync(string gameId, string decisionId, string sourceCardKey)
            => engine.SourceActionsAsync(gameId, decisionId, sourceCardKey);
    }

    private static void CheckCountedBills(string profile, Action<bool, string> check)
    {
        var state = ManaPaymentScenario.Snapshot(1);
        var payload = (PaymentPayload)state.Decision!.Payload;
        var parts = ImmutableArray.Create(new ManaBillPart("{129}", 1), new ManaBillPart("{U}", 2), new ManaBillPart("{W}", 1_000_000_000));
        var engine = new InteractionScenarioEngine();
        engine.Present(state with { Decision = state.Decision with { Payload = payload with { UnpaidMana = [], UnpaidManaParts = parts } } });
        using var app = new TableApplication(TestTableServices.For(engine), profile, initialState: engine.State) { Automated = true };
        app.EnableLiveTableStudy(); app.Initialize();
        var loading = Stopwatch.StartNew();
        int nextFrame = 1;
        while (app.TestPort.ManaJourney == null && loading.Elapsed < TimeSpan.FromSeconds(5)) {
            int frame = nextFrame++;
            app.Update(new(TimeSpan.FromSeconds(frame / 60.0), TimeSpan.FromSeconds(1.0 / 60)), new(), new(), new(1600, 900));
            app.ReadPresentation(); Thread.Yield();
        }
        var view = app.TestPort;
        File.WriteAllText(Path.Combine(profile, "counted-payment-diagnostic.json"), JsonSerializer.Serialize(new {
            view.Loaded, view.Error, view.ManaJourney, commands = view.Frame?.Drawing?.Commands.Count,
            state = view.Match?.Decision, cards = view.Frame?.Cards.Select(card => new { card.Id, card.Zone, card.Display.Size }).ToArray()
        }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
        check(view.ManaJourney is { Payment: true } bill && bill.Parts.SequenceEqual(parts),
            "A large exact bill preserves generic 129 and repeated colored counts directly without allocating or drawing one object per mana unit");
        check(view.ManaJourney!.FundingStatus != ManaFundingStatus.Funded && view.Hits.Any(hit => hit.Id == "mana-auto"),
            "A bill beyond the bounded preview allowance keeps the current manual payment controls reachable without a confident funding cue");
        int largeBillCommands = view.Frame!.Drawing!.Commands.Count;
        engine.Present(state with { Decision = state.Decision with {
            Payload = payload with { UnpaidMana = [], UnpaidManaParts = [parts[0], parts[1], new("{W}", 2)] }
        } });
        view.Accept(engine.State);
        for (int step = 0; step < 10; step++) {
            int frame = nextFrame++;
            app.Update(new(TimeSpan.FromSeconds(frame / 60.0), TimeSpan.FromSeconds(1.0 / 60)), new(), new(), new(1600, 900));
            app.ReadPresentation();
        }
        check(view.ManaJourney?.Parts.Length == 3 && Math.Abs(largeBillCommands - view.Frame!.Drawing!.Commands.Count) <= 32,
            "Changing two white requirements to a billion retains bounded composition work instead of adding per-unit drawing commands");
        var many = Enumerable.Range(1, 128).Select(value => new ManaBillPart("{" + value + "}", 1)).ToImmutableArray();
        engine.Present(state with { Decision = state.Decision with {
            Context = state.Decision.Context with { Message = "Pay {8256}." },
            Payload = payload with { UnpaidMana = [], UnpaidManaParts = many }
        } });
        view.Accept(engine.State);
        for (int step = 0; step < 10; step++) {
            int frame = nextFrame++;
            app.Update(new(TimeSpan.FromSeconds(frame / 60.0), TimeSpan.FromSeconds(1.0 / 60)), new(), new(), new(1600, 900));
            app.ReadPresentation();
        }
        check(view.ManaJourney == null && view.Hits.Any(hit => hit.Id == "confirm")
            && view.Frame!.Drawing!.Commands.Count < 2000,
            "A bill too complex for four readable rows safely keeps the exact engine instruction and normal manual controls instead of clipping, crashing or drawing an unbounded overlay");
        var poolState = ManaPaymentScenario.Snapshot(5);
        engine.Present(poolState with { Decision = poolState.Decision! with {
            Payload = ((PaymentPayload)poolState.Decision!.Payload) with { UnpaidManaParts = [new("{C}", 1)] }
        } });
        view.Accept(engine.State);
        for (int step = 0; step < 10; step++) {
            int frame = nextFrame++;
            app.Update(new(TimeSpan.FromSeconds(frame / 60.0), TimeSpan.FromSeconds(1.0 / 60)), new(), new(), new(1600, 900));
            app.ReadPresentation();
        }
        check(view.ManaJourney is { Advice: "Use floating mana", FundingStatus: ManaFundingStatus.Funded }
            && view.ManaSources.Count == 0 && view.Hits.Any(hit => hit.Id == "mana-pool:0:C" && hit.Intent is MatchIntent.SpendFloatingMana),
            "A pool-only witness points to the actual usable glowing pip instead of asking for nonexistent lit source cards");
        check(view.ManaJourney?.AvailableMana is "Mana available: 2+" or "Mana available: 2+ (1 floating)",
            "A regular payment totals floating mana and unused sources separately from the smaller exact bill's witness");
        var reductionState = ManaPaymentScenario.Snapshot(14);
        var reduction = (EntitySelectionPayload)reductionState.Decision!.Payload;
        engine.Present(reductionState with { Decision = reductionState.Decision with { Payload = reduction with { Complete = new("Done", false) } } });
        view.Accept(engine.State);
        for (int step = 0; step < 10; step++) {
            int frame = nextFrame++;
            app.Update(new(TimeSpan.FromSeconds(frame / 60.0), TimeSpan.FromSeconds(1.0 / 60)), new(), new(), new(1600, 900));
            app.ReadPresentation();
        }
        check(view.ManaJourney is { Parts.IsEmpty: true }
            && view.Frame!.Drawing!.Commands.OfType<Mana.Renderer.DrawCommand.Text>().Any(text => text.Value == "COST COVERED")
            && !view.Hits.Any(hit => hit.Id is "confirm" or "mana-auto" or "mana-cancel"),
            "An exact zero contribution bill remains readable but cannot fabricate Done authority when the current completion reply is disabled");
    }

    private static GameSnapshot CountedSourceOutput(int count, bool mixed)
    {
        var original = ManaPaymentScenario.Snapshot(1) with { DecisionOwnerId = 0 };
        string id = "counted-source-" + count + (mixed ? "-mixed" : "");
        var producer = original.Viewer!.Zone("Battlefield").Cards[0] with {
            VisualId = id, CombatId = id, Name = mixed ? "Empowered mana source" : "Everflowing Chalice",
            ArtName = mixed ? "Sol Ring" : "Everflowing Chalice", Selectable = true, Tapped = false,
            Counters = ImmutableDictionary<string, int>.Empty.Add("CHARGE", count)
        };
        var output = ImmutableDictionary<string, int>.Empty.Add("C", count);
        if (mixed) output = output.Add("U", 3);
        var funding = new ManaFundingContext(SemanticKnowledge.Known, ImmutableDictionary<string, int>.Empty,
            [new(id, [new([new(ActionCostKind.Tap, 1, true, "")],
                new(SemanticKnowledge.Known, [new(output)]), SemanticKnowledge.Known)])]);
        return original with {
            Players = original.Players.Select(player => player.Id != 0 ? player : player with {
                Zones = player.Zones.Select(zone => zone.Name == "Battlefield" ? zone with { Count = 1, Cards = [producer] } : zone).ToImmutableArray()
            }).ToImmutableArray(),
            Decision = original.Decision! with { Payload = ((PaymentPayload)original.Decision!.Payload) with {
                UnpaidMana = [], UnpaidManaParts = mixed ? [new("{1}", 1), new("{U}", 1)] : [new("{1}", 1)],
                FundingContext = funding, PayerId = 0, UsablePoolManaColors = []
            } }
        };
    }

    private static GameSnapshot FloatingPoolPreview()
    {
        var original = ManaPaymentScenario.Snapshot(0);
        var island = original.Viewer!.Zone("Battlefield").Cards.Single(card => card.VisualId == ManaPaymentScenario.Dual) with {
            VisualId = ManaPaymentScenario.Island, CombatId = ManaPaymentScenario.Island, Name = "Island", ArtName = "Island",
            Type = "Basic Land — Island", Text = "{T}: Add {U}."
        };
        return original with { DecisionOwnerId = 0, PriorityPlayerId = 0,
            Players = original.Players.Select(player => player.Id != 0 ? player : player with {
                Mana = ImmutableDictionary<string, int>.Empty.Add("C", 4),
                Zones = player.Zones.Select(zone => zone.Name == "Battlefield" ? zone with { Count = 1, Cards = [island] } : zone).ToImmutableArray()
            }).ToImmutableArray()
        };
    }

    private static void CheckCountedSourceOutputs(string profile, Action<bool, string> check)
    {
        var metrics = new Mana.Renderer.TextMetrics();
        foreach (var viewport in new[] { new Point(1000, 740), new Point(1600, 900) })
        foreach (float scale in new[] { 1f, 1.3f }) {
            string directory = Path.Combine(profile, $"source-outputs-{viewport.X}x{viewport.Y}-{(int)(scale * 100)}");
            Prepare(directory);
            (PlayPreferences.Load(directory) with { TextScale = scale }).Save(directory);
            var engine = new InteractionScenarioEngine();
            engine.Present(CountedSourceOutput(100, false));
            using var run = new PresentationRun(TestTableServices.For(engine), directory, engine.State, viewport);
            run.EnableLiveTableStudy();
            var trace = new List<object>();
            try {
                foreach (var example in new[] { (Count: 100, Mixed: false), (Count: 1024, Mixed: false), (Count: 129, Mixed: true) }) {
                    if (example.Count != 100) { engine.Present(CountedSourceOutput(example.Count, example.Mixed)); run.QueueObservation(engine.State); }
                    var ready = Stopwatch.StartNew();
                    do {
                        run.Tick(TimeSpan.FromSeconds(1.0 / 60), new()); Thread.Yield();
                    } while ((!run.View.Loaded || run.View.Match?.Revision != engine.State.Revision || run.View.ManaJourney == null)
                        && ready.Elapsed < TimeSpan.FromSeconds(5));
                    for (int frame = 0; frame < 10; frame++) run.Tick(TimeSpan.FromSeconds(1.0 / 60), new());
                    var view = run.View;
                    var drawing = run.Frame.Drawing;
                    string label = $"{example.Count}{(example.Mixed ? "+U3" : "")} at {scale:P0}, {viewport.X}x{viewport.Y}";
                    var expected = ((PaymentPayload)engine.State.Decision!.Payload).FundingContext!.Sources.Single();
                    check(view.ManaJourney is { Payment: true, FundingStatus: ManaFundingStatus.Funded }
                        && view.ManaSources.Count == 1 && view.ManaSources[0].SourceId == expected.SourceCardId
                        && view.ManaSources[0].Output.OrderBy(part => part.Key).SequenceEqual(expected.Routes[0].Production.Alternatives[0].Colors.OrderBy(part => part.Key)),
                        "The current small bill retains one exact full-output source witness: " + label);
                    var source = view.ManaSources[0];
                    var amounts = drawing.Commands.OfType<Mana.Renderer.DrawCommand.Text>()
                        .Where(text => text.Bold && text.Size == .64f && source.OutputBounds.Contains(new Point(text.X, text.Y))).ToArray();
                    var counts = source.Output.Values.Where(amount => amount > 1).Select(amount => amount.ToString()).ToArray();
                    var textBounds = amounts.Select(text => {
                        int natural = metrics.TextWidth(text.Value!, text.Size, text.Bold, drawing.TextScale);
                        var measured = metrics.TextSize(text.Value!, text.Size, natural, text.MaxLines, text.Bold, drawing.TextScale);
                        return new Microsoft.Xna.Framework.Rectangle(text.X, text.Y, measured.X, measured.Y);
                    }).ToArray();
                    var glyphs = drawing.Commands.Select(command => command switch {
                        Mana.Renderer.DrawCommand.Circle circle when circle.Radius == 13 => new Mana.Renderer.Pose(circle.Center, new Vector2(26)).Bounds,
                        Mana.Renderer.DrawCommand.Sprite sprite when sprite.Size == new Vector2(26) => new Mana.Renderer.Pose(sprite.Center, sprite.Size).Bounds,
                        _ => Microsoft.Xna.Framework.Rectangle.Empty
                    }).Where(bounds => !bounds.IsEmpty && source.OutputBounds.Contains(bounds)).ToArray();
                    var footprints = glyphs.Concat(textBounds).ToArray();
                    trace.Add(new { label, source, counts, amounts, glyphs, textBounds, bill = view.ManaJourney, engine.State.Revision, replies = engine.Replies.Count });
                    check(drawing.TextScale == scale && counts.Order().SequenceEqual(amounts.Select(text => text.Value!).Order())
                        && amounts.All(text => text.Width >= metrics.TextWidth(text.Value!, text.Size, text.Bold, drawing.TextScale))
                        && textBounds.All(source.OutputBounds.Contains),
                        "Every full source quantity fits its actual painted text allocation and reserved output footprint: " + label);
                    check(glyphs.Length == source.Output.Count && footprints.SelectMany((bounds, index) => footprints.Skip(index + 1)
                            .Select(other => !bounds.Intersects(other))).All(clear => clear),
                        "Current output glyphs and complete quantity labels remain distinct without overlap: " + label);
                    var visible = new Microsoft.Xna.Framework.Rectangle(0, 0, 1600, view.DesignHeight);
                    var fitted = Mana.Renderer.RenderViewport.Fit(viewport, view.DesignHeight);
                    var topLeft = fitted.ToPhysical(source.OutputBounds.Location.ToVector2());
                    var bottomRight = fitted.ToPhysical(new Vector2(source.OutputBounds.Right, source.OutputBounds.Bottom));
                    check(visible.Contains(source.OutputBounds) && topLeft.X >= 0 && topLeft.Y >= 0
                        && bottomRight.X <= viewport.X && bottomRight.Y <= viewport.Y
                        && !view.ManaJourney!.Bounds.Intersects(source.OutputBounds),
                        "The current full output stays inside the fitted viewport and outside the exact bill: " + label);
                    check(engine.Replies.Count == 0 && view.Match!.Decision!.Id == engine.State.Decision!.Id
                        && view.Match.Viewer!.Mana.Count == 0 && view.Match.Viewer.Zone("Battlefield").Cards.All(card => !card.Tapped),
                        "Reading and refreshing the current source witness submits no command and spends no resources: " + label);
                    if (example.Mixed && scale == 1.3f && viewport.X == 1000) {
                        var beforeCamera = view.Match;
                        for (int step = 0; step < 40 && view.ManaSources.Single().Bounds.Right <= visible.Right; step++)
                            run.Tick(TimeSpan.FromSeconds(.05), new(), new(Keys.A, Keys.LeftShift));
                        run.Tick(TimeSpan.FromSeconds(1.0 / 60), new());
                        var edge = view.ManaSources.Single();
                        trace.Add(new { label = "partly-visible-source", source = edge, view.BoardView, state = view.Match });
                        check(edge.Bounds.Left < visible.Right && edge.Bounds.Right > visible.Right
                            && visible.Contains(edge.OutputBounds),
                            "Panning a current source partly past the right edge keeps its complete mixed output inside the viewport");
                        for (int step = 0; step < 10 && visible.Intersects(view.ManaSources.Single().Bounds); step++)
                            run.Tick(TimeSpan.FromSeconds(.05), new(), new(Keys.A, Keys.LeftShift));
                        run.Tick(TimeSpan.FromSeconds(1.0 / 60), new());
                        var offscreen = view.ManaSources.Single();
                        trace.Add(new { label = "offscreen-source", source = offscreen, view.BoardView, state = view.Match });
                        check(!visible.Intersects(offscreen.Bounds) && !visible.Intersects(offscreen.OutputBounds)
                            && offscreen.OutputBounds.Left >= visible.Right,
                            "Continuing the same camera pan moves a fully offscreen source's output with it instead of pinning an orphan label to the edge");
                        check(ReferenceEquals(view.Match, beforeCamera) && engine.Replies.Count == 0,
                            "The edge and offscreen output journey changes only the presentation camera, preserving the exact current observation and zero commands");
                    }
                }
            } finally {
                File.WriteAllText(Path.Combine(directory, "counted-source-output-diagnostic.json"), JsonSerializer.Serialize(trace,
                    new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            }
        }
    }

    private static void Prepare(string profile)
    {
        Directory.CreateDirectory(profile);
        (PlayPreferences.Load(profile) with { Automatic = false, Sounds = false, ReducedMotion = true }).Save(profile);
    }

    private ManaPaymentSmoke(TableWindow.Probe view, ExperienceLabSession lab, Point viewport, InteractionScenarioEngine engine,
                             bool fixtureArt = false)
    {
        this.view = view; this.lab = lab; this.viewport = viewport; window = view; this.fixtureArt = fixtureArt;
        Move(new(12, 65));
        foreach (var example in new[] { (Count: 100, Mixed: false), (Count: 1024, Mixed: false), (Count: 129, Mixed: true) }) {
            Step(() => { engine.Present(CountedSourceOutput(example.Count, example.Mixed)); view.Accept(engine.State); });
            Wait(() => view.Loaded && view.Match?.Revision == engine.State.Revision && view.ManaJourney != null
                && view.Match.Viewer!.Zones.SelectMany(zone => zone.Cards).All(card => view.Art(card) != null)
                && view.Match.Decision!.Context.Source?.Card is { } pendingCard && view.Art(pendingCard) != null
                && view.Now - lastStep >= .3, () => {
                var output = ((PaymentPayload)engine.State.Decision!.Payload).FundingContext!.Sources.Single();
                Check(view.ManaJourney is { FundingStatus: ManaFundingStatus.Funded }
                    && view.ManaSources.Count == 1 && view.ManaSources[0].SourceId == output.SourceCardId
                    && view.ManaSources[0].Output.OrderBy(part => part.Key)
                        .SequenceEqual(output.Routes[0].Production.Alternatives[0].Colors.OrderBy(part => part.Key))
                    && engine.Replies.Count == 0,
                    "The GPU capture paints the current complete source output without submitting a command: " + example.Count);
                string name = "source-output-" + example.Count + (example.Mixed ? "-blue3" : "");
                Capture(name);
                File.WriteAllText(Path.Combine(view.Profile, name + ".json"), JsonSerializer.Serialize(new {
                    state = view.Match, frame = view.Frame!.Observe(), source = view.ManaSources.Single(), view.ManaJourney,
                    viewport, view.TextScale, view.TableStudyEnabled, replies = engine.Replies.Count,
                    artworkSource = ArtworkSource, realArtwork = RealArtwork,
                    scope = $"Actual GPU surface and full window with {ArtworkDescription}; authored output, no rules simulation or human approval."
                }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            });
        }
        bool previewKnown = true;
        string inspectedHandKey = "";
        string inspectedDecision = "";
        bool phaseStopped = false;
        Microsoft.Xna.Framework.Rectangle phaseBounds = default;
        Step(() => {
            engine.SourceActionRead = (game, decision, key) => {
                var state = engine.State;
                var funding = new ManaFundingContext(SemanticKnowledge.Known, state.Viewer!.Mana,
                    [new(ManaPaymentScenario.Island, [new([new(ActionCostKind.Tap, 1, true, "")],
                        new(SemanticKnowledge.Known, [new(ImmutableDictionary<string, int>.Empty.Add("U", 1))]), SemanticKnowledge.Known)])]);
                return new(game, decision, key, ManaPaymentScenario.Spell,
                    [new("floating-preview-cast", "cast", "Cast Faerie Vandal") { CostPreview = previewKnown
                        ? new([new(ActionCostKind.Mana, 1, false, "") { ManaSymbols = ["{U}"] }], SemanticKnowledge.Known, funding) : null }]) {
                    Revision = state.Revision
                };
            };
            engine.Present(FloatingPoolPreview()); view.Accept(engine.State); Move(new(12, 65));
        });
        Wait(() => view.Loaded && view.Match?.Revision == engine.State.Revision
            && view.DisplayedPose(ManaPaymentScenario.Spell) != null
            && view.Match.Viewer!.Zones.SelectMany(zone => zone.Cards).All(card => view.Art(card) != null),
            () => MoveCard(ManaPaymentScenario.Spell));
        bool PoolAccent() => view.ManaPoolBadge(0)?.Parts.SingleOrDefault(part => part.Key == "C") is { } pip
            && view.Frame!.Drawing!.Commands.OfType<Mana.Renderer.DrawCommand.Ring>().Count(ring => ring.Radius == 14 && ring.Width == 1
                && ring.Center == new Vector2(pip.Bounds.X + 11, pip.Bounds.Center.Y)) == 1;
        Wait(() => view.ManaJourney is { Payment: false, FundingStatus: ManaFundingStatus.Funded }, () => {
            Check(PoolAccent() && view.ManaSources is [{ SourceId: ManaPaymentScenario.Island }]
                && view.ManaPoolBadge(0) is { Total: 4, Parts: [{ Key: "C", Amount: "4" }] }
                && view.Hits.Single(hit => hit.Id == "mana-pool:0:C").Intent is MatchIntent.OpenManaPool
                && engine.Replies.Count == 0 && CaptionClearsSeat(),
                "The loaded physical hand preview connects its funded {1}{U} cost to the actual C4 pip and Island while preserving the full count, inspection gesture and portrait controls");
            Capture("pool-preview-funded");
            File.WriteAllText(Path.Combine(view.Profile, "pool-preview-funded.json"), JsonSerializer.Serialize(new {
                state = view.Match, frame = view.Frame!.Observe(), view.ManaJourney, sources = view.ManaSources,
                pool = view.ManaPoolBadge(0), viewport, view.TextScale, replies = engine.Replies.Count,
                artworkSource = ArtworkSource, realArtwork = RealArtwork,
                scope = $"Actual GPU hand-hover preview with {ArtworkDescription}; nominal witness, no payment or human UX approval."
            }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            MoveCard(ManaPaymentScenario.Spell);
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.Spell), () => {
            Check(view.ManaJourney is { Payment: false } && engine.Replies.Count == 0,
                "The physical hand-card click pins the actual current cost reader before inspecting its floating mana");
            previewKnown = false; engine.Present(engine.State); view.Accept(engine.State);
        });
        Wait(() => view.Match?.Revision == engine.State.Revision && view.ManaJourney is { FundingStatus: null, Advice: "Choose an action" }, () => {
            Check(!PoolAccent() && view.ManaSources.Count == 0 && view.ManaPoolBadge(0) is { Total: 4, Parts: [{ Amount: "4" }] }
                && view.Hits.Single(hit => hit.Id == "mana-pool:0:C").Intent is MatchIntent.OpenManaPool && engine.Replies.Count == 0,
                "Replacing that exact cost preview with an unreported cost withdraws the pool and source estimates while preserving the actual C4 count and read-only pip action");
            var bill = view.ManaJourney!;
            var field = view.Frame!.Cards.Where(card => card.Zone == "Battlefield").ToArray();
            Check(view.TableStudyEnabled && field.Length > 0
                && new Microsoft.Xna.Framework.Rectangle(0, 0, 1600, view.DesignHeight).Contains(bill.Bounds)
                && field.All(card => !bill.Bounds.Intersects(card.Display.Bounds)),
                "The unreported-cost bill reserves every current physical battlefield face and stays inside the viewport after its funding metadata disappears");
            File.WriteAllText(Path.Combine(view.Profile, "pool-preview-withdrawn.json"), JsonSerializer.Serialize(new {
                state = view.Match, frame = view.Frame!.Observe(), bill,
                battlefield = field.Select(card => new { card.Id, Bounds = card.Display.Bounds }).ToArray(),
                pool = view.ManaPoolBadge(0), viewport, view.TextScale, replies = engine.Replies.Count,
                artworkSource = ArtworkSource, realArtwork = RealArtwork,
                scope = "Current-frame physical face and bill geometry after metadata withdrawal; sparse authored table, no packed-table guarantee or human approval."
            }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            inspectedHandKey = view.Frame.Cards.Single(card => card.Id == ManaPaymentScenario.Spell && card.Focused).Card.Key;
            inspectedDecision = view.Match!.Decision!.Id;
            Capture("pool-preview-withdrawn"); MoveHit("mana-pool:0:C");
        }); Click();
        Wait(() => view.ManaPoolDetail != null, () => {
            var currentFrame = view.Frame ?? throw new InvalidOperationException("Mana reading has no current presentation frame.");
            Check(view.ManaPoolDetail is { Total: 4 } && ReaderReady(ManaPaymentScenario.Spell)
                && currentFrame.Cards.Single(card => card.Id == ManaPaymentScenario.Spell && card.Focused).Card.Key == inspectedHandKey
                && view.Match!.Decision!.Id == inspectedDecision && view.ManaJourney is { Payment: false, FundingStatus: null, Advice: "Choose an action" }
                && currentFrame.Cards.Any(card => card.Id == ManaPaymentScenario.Island && card.Zone == "Battlefield")
                && PoolReadingClearsContext(view) && PoolReadingIsolated(view) && engine.Replies.Count == 0,
                "The physical C4 inspection expands beside its own portrait while the exact pinned hand occurrence, physical Island and current unknown-funding bill remain visible with passive hits and zero commands");
            File.WriteAllText(Path.Combine(view.Profile, "pool-preview-inspect.json"), JsonSerializer.Serialize(new {
                state = view.Match, frame = currentFrame.Observe(), view.ManaJourney,
                pool = view.ManaPoolDetail, pinnedKey = inspectedHandKey, viewport, view.TextScale, replies = engine.Replies.Count,
                artworkSource = ArtworkSource, realArtwork = RealArtwork,
                scope = "Current expanded same-seat mana, retained current reader and bill, measured physical geometry and isolated input; authored presentation, no human acceptance."
            }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            Capture("pool-preview-inspect");
            MoveHit("close-overlay");
        }); Click();
        Wait(() => view.Overlay.Length == 0, () => {
            Check(ReaderReady(ManaPaymentScenario.Spell)
                && view.Frame!.Cards.Single(card => card.Id == ManaPaymentScenario.Spell && card.Focused).Card.Key == inspectedHandKey
                && view.Match!.Decision!.Id == inspectedDecision && view.ManaJourney is { Payment: false, Advice: "Choose an action" }
                && engine.Replies.Count == 0,
                "Dismissing physical mana reading preserves the same valid pinned card and bill without a second hand click or any game command");
            Capture("pool-preview-after-close");
            CheckReaderControls("artwork-after-close");
            CheckReaderBodyPhase();
            CompleteActionLabelChecks.Run(view.Frame!, "read-card-rules", "Rules", Check);
            MoveHit("read-card-rules");
        });
        Click();
        Wait(() => ReaderReady(ManaPaymentScenario.Spell) && ReaderShowsRules(view), () => {
            CheckReaderControls("rules-face");
            CompleteActionLabelChecks.Run(view.Frame!, "read-card-rules", "Artwork", Check);
            Capture("reader-controls-rules"); MoveHit("read-card-rules");
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.Spell) && !ReaderShowsRules(view), () => {
            CheckReaderControls("artwork-returned");
            CompleteActionLabelChecks.Run(view.Frame!, "read-card-rules", "Rules", Check);
            Capture("reader-controls-artwork");
            phaseStopped = PlayPreferences.Load(view.Profile).Stops.Contains("MAIN2");
            phaseBounds = view.Hits.Single(hit => hit.Id == "phase-stop:MAIN2").Bounds;
            MoveHit("phase-stop:MAIN2");
        }); Click();
        Step(() => {
            Check(PlayPreferences.Load(view.Profile).Stops.Contains("MAIN2") != phaseStopped
                && view.Hits.Single(hit => hit.Id == "phase-stop:MAIN2").Bounds == phaseBounds && SameCurrentReader(),
                "The physical phase click changes only its own saved stop while the exact reader and bill remain current");
            MoveHit("phase-stop:MAIN2");
        }); Click();
        Step(() => {
            Check(PlayPreferences.Load(view.Profile).Stops.Contains("MAIN2") == phaseStopped && SameCurrentReader(),
                "The physical second phase click restores the saved stop without spending, casting or replacing the pinned occurrence");
            finished = true; Save(null); window.Exit();
        });
        bool SameCurrentReader() => ReaderReady(ManaPaymentScenario.Spell)
            && view.Frame!.Cards.Single(card => card.Id == ManaPaymentScenario.Spell && card.Focused).Card.Key == inspectedHandKey
            && view.Match!.Decision!.Id == inspectedDecision
            && view.ManaJourney is { Payment: false, SourceId: ManaPaymentScenario.Spell, Advice: "Choose an action" } bill
            && bill.Symbols.SequenceEqual(["{1}", "{U}"])
            && view.Frame!.Cards.Any(card => card.Id == ManaPaymentScenario.Island && card.Zone == "Battlefield")
            && engine.Replies.Count == 0;
        void CheckReaderControls(string label) {
            File.WriteAllText(Path.Combine(view.Profile, "reader-controls-" + label + ".json"),
                JsonSerializer.Serialize(ReaderControlFacts(view, engine.Replies.Count, ArtworkSource), new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            var geometry = ReaderControlGeometry(view);
            Check(geometry.Clear, "The complete physical reader footer and shadow stay clear of the phase arc, current actions, cards and bill");
            Check(geometry.FooterOwnsCenter && geometry.PhaseOwnCenters && SameCurrentReader(),
                "The physical reader footer and phase centers keep separate current targets with the exact pinned card, bill and zero commands");
            var frame = view.Frame!;
            var metrics = new Mana.Renderer.TextMetrics();
            bool IsLandReadout(string? value) => value != null && (value.EndsWith(" land", StringComparison.Ordinal)
                || value.EndsWith(" lands", StringComparison.Ordinal)
                || value.Contains(" untapped", StringComparison.Ordinal) && value.Contains(" tapped", StringComparison.Ordinal));
            var printedReadouts = frame.Drawing.Commands.OfType<Mana.Renderer.DrawCommand.Text>()
                .Where(text => IsLandReadout(text.Value))
                .Select(text => {
                    var size = metrics.TextSize(text.Value!, text.Size, text.Width, text.MaxLines, text.Bold, frame.Drawing.TextScale);
                    return new { Value = text.Value!, bounds = new Microsoft.Xna.Framework.Rectangle(text.X, text.Y, size.X, size.Y),
                        text.Size, text.Width, text.MaxLines, text.Bold, frame.Drawing.TextScale };
                }).ToArray();
            var observedFrame = frame.Observe();
            var readouts = observedFrame.Text.Where(text => !text.Centered && IsLandReadout(text.Value)).Select(text => {
                var size = text.Bounds.Height == 0 ? metrics.TextSize(text.Value, text.Size, text.Bounds.Width,
                    text.MaxLines, text.Bold, text.TextScale) : new Point(text.Bounds.Width, text.Bounds.Height);
                return new { text.Value, bounds = new Microsoft.Xna.Framework.Rectangle(text.Bounds.X, text.Bounds.Y, size.X, size.Y), text.Size };
            }).ToArray();
            var state = view.Match!;
            var opponents = state.Players.Where(player => player.Id != state.ViewerId).ToArray();
            var worldReadouts = view.ReadoutPlans;
            string[] LandLabels(Player player) {
                var lands = Mana.Magic.PublicResources.Lands(player);
                return [(player.Id == state.ViewerId ? "" : player.Name + " · ") + lands.Total + (lands.Total == 1 ? " land" : " lands"), lands.Untapped + " untapped · " + lands.Tapped + " tapped"];
            }
            bool SameLabels(IEnumerable<string> actual, Player player) => actual.OrderBy(value => value, StringComparer.Ordinal)
                .SequenceEqual(LandLabels(player).OrderBy(value => value, StringComparer.Ordinal));
            var readerSurfaces = ReaderOcclusionSurfaces(view);
            var coveredPlayers = worldReadouts.Values.Where(group => group.Pieces.Any(piece => readerSurfaces.Any(piece.Intersects)))
                .Select(group => group.PlayerId).ToHashSet();
            bool exactGroups = worldReadouts.Count == opponents.Length && opponents.All(player => worldReadouts.ContainsKey(player.Id))
                && opponents.All(player => {
                    var group = worldReadouts[player.Id];
                    var emitted = printedReadouts.Where(text => group.Pieces.Contains(text.bounds)).ToArray();
                    if (coveredPlayers.Contains(player.Id)) return emitted.Length == 0 && group.Pieces.All(piece => !view.SeatReadouts.Contains(piece));
                    return emitted.Length == 2 && SameLabels(emitted.Select(text => text.Value), player);
                });
            var localReadouts = printedReadouts.Where(text => !worldReadouts.Values.Any(group => group.Pieces.Contains(text.bounds))).ToArray();
            exactGroups &= localReadouts.Length == 2 && SameLabels(localReadouts.Select(text => text.Value), state.Viewer!);
            var boardViewport = new Microsoft.Xna.Framework.Rectangle(0, 54, 1600, 724);
            var expectedReadouts = printedReadouts.Select(text => new { text.Value, text.bounds, text.Size }).ToArray();
            var exactObservedReadouts = expectedReadouts.OrderBy(text => text.Value, StringComparer.Ordinal).ThenBy(text => text.bounds.X).ThenBy(text => text.bounds.Y)
                .SequenceEqual(readouts.OrderBy(text => text.Value, StringComparer.Ordinal).ThenBy(text => text.bounds.X).ThenBy(text => text.bounds.Y));
            var nameplates = frame.Hits.Where(hit => hit.Id.StartsWith("focus:", StringComparison.Ordinal)
                    && hit.Intent is MatchIntent.OpenZone { Zone: "Battlefield" })
                .Select(hit => new { hit.Id, hit.Bounds, intent = hit.Intent.ToString() }).ToArray();
            bool exactNameplates = nameplates.Select(hit => hit.Id).Order(StringComparer.Ordinal)
                .SequenceEqual(opponents.Where(player => !coveredPlayers.Contains(player.Id)).Select(player => "focus:" + player.Id).Order(StringComparer.Ordinal));
            var seatGeometry = ReaderSeatReadoutGeometry(view);
            var bill = view.ManaJourney;
            File.WriteAllText(Path.Combine(view.Profile, "reader-bill-public-readouts-" + label + ".json"),
                JsonSerializer.Serialize(new { state, frame = observedFrame, printedReadouts, worldReadouts, expectedReadouts, readouts, nameplates,
                    exactGroups, exactObservedReadouts, coveredPlayers, readerSurfaces, exactNameplates, seatGeometry,
                    currentBill = bill, currentReader = SameCurrentReader(), replies = engine.Replies.Count,
                    artworkSource = ArtworkSource, realArtwork = RealArtwork,
                    scope = "Exact current visible world groups and emitted land labels, observed clipped screen text, and current focus/nameplate hits; no seat-placement formula."
                }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            Check(exactGroups && exactObservedReadouts && readouts.Length == expectedReadouts.Length && exactNameplates
                && seatGeometry.Clear && seatGeometry.CoveredTargetsRetired && seatGeometry.UncoveredVisible
                && bill != null && readouts.All(text => !bill.Bounds.Intersects(text.bounds))
                && nameplates.All(hit => !bill.Bounds.Intersects(hit.Bounds)),
                "The current exact printed-cost bill stays clear of every visible land summary and nameplate, while only geometrically covered reader groups lose their paint and targets");
        }
        void CheckReaderBodyPhase() {
            var frame = view.Frame!;
            var reader = frame.Cards.Single(card => card.Id == ManaPaymentScenario.Spell && card.Focused);
            var commands = frame.Drawing.Commands;
            var artwork = view.Art(reader.Card);
            int artIndex = Enumerable.Range(0, commands.Count).FirstOrDefault(index =>
                commands[index] is Mana.Renderer.DrawCommand.Surface surface
                    && artwork != null && ReferenceEquals(surface.Texture, artwork) && surface.Pose == reader.Display, -1);
            var paint = new List<(string Kind, Microsoft.Xna.Framework.Rectangle Bounds)>();
            if (artIndex >= 0) {
                paint.Add(("artwork", reader.Display.Bounds));
                // Read the actual contiguous backing/shadow surfaces emitted
                // before this artwork; do not duplicate their renderer offsets.
                for (int index = artIndex - 1; index >= 0
                    && commands[index] is Mana.Renderer.DrawCommand.Surface { Texture: null } surface; index--)
                    paint.Add(("backing-or-shadow", surface.Pose.Bounds));
            }
            foreach (var border in commands.OfType<Mana.Renderer.DrawCommand.CardFrame>()
                .Where(border => border.Pose.Center == reader.Display.Center
                    && border.Pose.Size.X >= reader.Display.Size.X && border.Pose.Size.Y >= reader.Display.Size.Y)) {
                var bounds = border.Pose.Bounds;
                bounds.Inflate((border.Width + 1) / 2, (border.Width + 1) / 2);
                paint.Add(("card-frame", bounds));
            }
            var phases = frame.Hits.Where(hit => hit.Intent is MatchIntent.TogglePhaseStop).ToArray();
            var arc = frame.Scene!.Seat(view.Match!.ViewerId).Geometry.TurnControls.ArcBounds;
            var fullPaint = paint.Select(part => part.Bounds).DefaultIfEmpty().Aggregate(Microsoft.Xna.Framework.Rectangle.Union);
            Capture("reader-body-phase-before-assert");
            File.WriteAllText(Path.Combine(view.Profile, "reader-body-phase-before-assert.json"), JsonSerializer.Serialize(new {
                state = view.Match, frame = frame.Observe(), reader.Id, reader.Card.Key, reader.Zone, reader.Display, reader.ReaderTarget,
                artIndex, paint = paint.Select(part => new { part.Kind, part.Bounds }).ToArray(), fullPaint, phaseArc = arc,
                phases = phases.Select(hit => new { hit.Id, hit.Bounds, centerHit = view.HitAt(hit.Bounds.Center)?.Id }).ToArray(),
                footer = ReaderControlGeometry(view), currentReader = SameCurrentReader(), view.ManaJourney,
                viewport, view.TextScale, replies = engine.Replies.Count,
                artworkSource = ArtworkSource, realArtwork = RealArtwork,
                scope = "Actual current artwork/backing/shadow surfaces and emitted card-frame strokes versus visible phase controls; no layout formula or human approval."
            }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
            Check(artIndex >= 0 && paint.Count(part => part.Kind == "backing-or-shadow") >= 2
                && paint.Any(part => part.Kind == "card-frame") && phases.Length > 0 && SameCurrentReader(),
                "The phase-clearance checkpoint contains the actual full artwork, backing/shadow and frame of the same current reader with its bill and zero commands");
            Check(paint.All(part => !part.Bounds.Intersects(arc)
                    && phases.All(phase => !part.Bounds.Intersects(phase.Bounds))),
                "The complete current reader artwork, backing/shadow and card-frame paint stay clear of the actual visible phase controls");
        }
    }

    private ManaPaymentSmoke(TableApplication.Probe view, ExperienceLabSession lab, Point viewport, TableWindow.Probe? window = null,
                             bool fixtureArt = false)
    {
        this.view = view; this.lab = lab; this.viewport = viewport; this.window = window; this.fixtureArt = fixtureArt;
        Move(new(12, 65));
        Wait(() => view.Loaded && view.DisplayedPose(ManaPaymentScenario.Spell) != null
            && (window == null || lab.State.Viewer!.Zones.SelectMany(zone => zone.Cards).All(card => view.Art(card) != null)), () => MoveCard(ManaPaymentScenario.Spell));
        Wait(() => view.ManaJourney is { Payment: false, FundingStatus: ManaFundingStatus.Funded }, () => {
            Check(lab.ManaPaymentReplies.Count == 0 && view.HoverPreview == null,
                "Hovering a hand cost reads current funding without enlarging the card, spending mana or submitting any action");
            Check(view.ManaJourney is { AvailableMana: "Mana available: 4+" },
                "The ordinary hand-cost preview displays the known physical-source total and marks its incomplete projection");
            Check(view.ManaJourney!.Symbols.SequenceEqual(["{1}", "{U}"])
                && view.ManaSources.Count == 2
                && view.ManaSources.Count(source => source.SourceId == ManaPaymentScenario.Dual) == 1
                && view.ManaSources.Single(source => source.SourceId == ManaPaymentScenario.Dual).Output.GetValueOrDefault("U") == 1,
                "A lifted cost points at one physical dual-land contribution; its two alternatives do not become two available mana");
            Check(view.ManaPoolBadge(0) is { Total: 0, Parts.Length: 0 },
                "Suggested source output never appears as floating mana beside the portrait");
            Check(CaptionClearsSeat(), "The lifted hand cost stays clear of the portrait, turn controls and actual floating-pool area");
            initialRingPose = view.DisplayedPose(ManaPaymentScenario.Ring);
            Capture("01-hover-cost-sources"); MoveCard(ManaPaymentScenario.Spell);
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.Spell) && view.Hits.Any(hit => hit.Id == "read-card-action"), () => {
            Check(view.ManaJourney is { } cost && !cost.Bounds.Intersects(view.DisplayedPose(ManaPaymentScenario.Spell)!.Value.Bounds)
                && lab.ManaPaymentReplies.Count == 0,
                "The readable full card retains its rules and a separate adjacent cost; opening it remains noncommitting");
            Capture("02-card-cost-sources"); MoveHit("read-card-action");
        }); Click();
        Wait(() => lab.StageIndex == 1 && !view.Busy && view.ManaJourney is { Payment: true }, () => {
            Check(view.ManaJourney!.SourceId == ManaPaymentScenario.Spell && view.ManaJourney.Symbols.SequenceEqual(["{1}", "{U}"])
                && view.Frame!.Cards.Count(card => CardViews.Identity(card.Card) == ManaPaymentScenario.Spell) == 1
                && !view.Hits.Any(hit => hit.Id is "confirm" or "cancel") && view.Hits.Any(hit => hit.Id == "mana-auto"),
                "Committing the card keeps one source occurrence and moves the exact unpaid bill and payment controls onto that card");
            Capture("03-exact-bill"); MoveCard(ManaPaymentScenario.Ring);
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.Ring) && view.Hits.Any(hit => hit.Id == "read-card-action"), () => MoveHit("read-card-action")); Click();
        Wait(() => lab.StageIndex == 2 && !view.Busy && view.ManaJourney?.Symbols.SequenceEqual(["{U}"]) == true
            && SettledTapped(ManaPaymentScenario.Ring), () => {
            Check(lab.State.Viewer!.Zone("Battlefield").Cards.Single(card => card.VisualId == ManaPaymentScenario.Ring).Tapped
                && view.ManaPoolBadge(0)?.Parts.SingleOrDefault(part => part.Key == "C")?.Amount == "1"
                && view.Hits.Single(hit => hit.Id == "mana-pool:0:C").Intent is MatchIntent.OpenManaPool,
                "The rock visibly turns, generic debt disappears, and its actual leftover colorless pip stays distinct from the unpaid blue");
            var tappedRing = view.DisplayedPose(ManaPaymentScenario.Ring)!.Value;
            Check(initialRingPose is { } untappedRing && untappedRing.Size == tappedRing.Size
                && tappedRing.Bounds.Width > untappedRing.Bounds.Width
                && tappedRing.Bounds.Height < untappedRing.Bounds.Height
                && Math.Abs(Math.Abs(MathHelper.WrapAngle(tappedRing.Angle - untappedRing.Angle)) - MathHelper.PiOver2) < .01f,
                "A settled rock keeps the same physical face and makes a visibly wider, shorter quarter-turn on its seated plane rather than cancelling the tap by swapping dimensions; "
                    + $"before {initialRingPose}; tapped {tappedRing}");
            Capture("04-rock-tapped-blue-remains"); MoveHit("mana-pool:0:C");
        });
        Wait(() => HasText("Colorless mana · 1") && HasText("Not usable for the remaining cost"), () => {
            Check(lab.StageIndex == 2 && lab.ManaPaymentReplies.Count == 2
                && view.ManaJourney?.Symbols.SequenceEqual(["{U}"]) == true
                && view.Hits.Single(hit => hit.Id == "mana-pool:0:C").Intent is MatchIntent.OpenManaPool,
                "Hover explains the actual colorless pip's exclusion from the remaining blue bill without spending mana or changing the pending card");
            Check(view.ManaSources.Any(source => source.SourceId == ManaPaymentScenario.Dual && !source.OutputBounds.IsEmpty)
                && PoolCaptionClearsPayment(view, "Colorless mana · 1", "Not usable for the remaining cost", out _),
                "The complete hover caption and backing clear the current blue source face and output symbol, pending card and exact bill");
            Capture("04a-colorless-cannot-pay-blue");
        }); Click();
        Wait(() => view.ManaPoolDetail != null, () => {
            Check(lab.StageIndex == 2 && lab.ManaPaymentReplies.Count == 2 && view.ManaPoolDetail is { Total: 1 }
                && view.ManaJourney is { Payment: true, SourceId: ManaPaymentScenario.Spell } current
                && current.Symbols.SequenceEqual(["{U}"]) && PoolReadingClearsContext(view) && PoolReadingIsolated(view),
                "An excluded C1 payment pip expands in place with the same unpaid blue bill and physical source visible while payment actions stay passive");
            Capture("04b-read-unspent-colorless"); MoveHit("close-overlay");
        }); Click();
        Wait(() => view.Overlay.Length == 0, () => {
            Check(lab.StageIndex == 2 && lab.ManaPaymentReplies.Count == 2
                && view.ManaJourney is { Payment: true } current && current.Symbols.SequenceEqual(["{U}"]),
                "Closing the contextual pool reading preserves the same unpaid blue decision before the existing source-payment journey continues");
            MoveCard(ManaPaymentScenario.Dual);
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.Dual) && view.Hits.Any(hit => hit.Id == "read-card-action"), () => {
            Check(view.Frame!.Drawing!.Commands.OfType<Mana.Renderer.DrawCommand.Text>().Any(text => text.Value?.Contains("Add") == true),
                "A flexible mana source exposes its current symbol-bearing choices on its own readable card");
            Check(view.ManaJourney is { SourceZone: "Stack" } bill
                && !bill.Bounds.Intersects(view.DisplayedPose(ManaPaymentScenario.Dual)!.Value.Bounds)
                && !view.Hits.Where(hit => hit.Id == "source-actions-surface").Any(hit => hit.Bounds.Intersects(bill.Bounds)),
                "Reading a dual source keeps its current color choices and the pending spell's exact bill visible in separate adjacent space");
            Capture("04c-dual-source-color-choices");
            MoveHit("read-card-action");
        }); Click();
        Wait(() => lab.StageIndex == 3 && !view.Busy && view.Match?.Stack.Length == 1, () => {
            Check(view.ManaJourney == null && view.Match!.Stack[0].Card?.VisualId == ManaPaymentScenario.Spell
                && lab.State.Viewer!.Zone("Battlefield").Cards.Single(card => card.VisualId == ManaPaymentScenario.Dual).Tapped
                && view.ManaPoolBadge(0)?.Parts.Single(part => part.Key == "C")?.Amount == "1",
                "The blue source turns, the exact bill retires, and the same paid card reaches the stack while real unspent colorless remains");
            Capture("05-paid-card-on-stack"); MoveHit("confirm");
        }); Click();
        Wait(() => lab.StageIndex == 4 && !view.Busy, () => {
            Check(lab.State.Viewer!.Zone("Battlefield").Cards.Any(card => card.VisualId == ManaPaymentScenario.Spell)
                && lab.ManaPaymentReplies.Count == 4,
                "The authored response window settles into the same battlefield card after exactly the intended scoped gestures");
            Load(5);
        });
        Wait(() => view.ManaJourney?.Symbols.SequenceEqual(["{1}", "{C}"]) == true
            && view.Hits.Any(hit => hit.Id == "mana-pool:0:C" && hit.Intent is MatchIntent.SpendFloatingMana), () => {
            Check(view.ManaJourney!.Symbols.Contains("{C}") && view.ManaJourney.Symbols.Contains("{1}"),
                "An exact colorless requirement and a generic requirement retain different printed symbols");
            Check(view.ManaJourney.SourceZone == "Stack" && CaptionClearsSeat(),
                "A payment source still present in a zone anchors its bill to the pending source reference and keeps the portrait and usable pip unobscured");
            Capture("06-colorless-pip-can-pay"); MoveHit("mana-pool:0:C");
        });
        Wait(() => HasText("Colorless mana · 1") && HasText("Spend"), () => {
            Check(!HasText("Not usable for the remaining cost") && lab.ManaPaymentReplies.Count == 0,
                "A current usable colorless pip retains its Spend guidance and hover alone never pays the exact colorless bill");
            Check(PoolCaptionClearsPayment(view, "Colorless mana · 1", "Spend", out _),
                "The usable-pip caption keeps the current bill, source faces and output quantities unobscured before payment");
            Capture("06a-hover-current-spend");
        }); Click();
        Wait(() => lab.StageIndex == 6 && !view.Busy, () => {
            Check(lab.ManaPaymentReplies[^1] is SpendPoolMana { Color: "C" }
                && view.ManaJourney?.Symbols.SequenceEqual(["{1}"]) == true
                && view.ManaPoolBadge(0) is { Total: 0, Parts.Length: 0 },
                "Only a current usable floating pip spends one exact color, immediately shrinking the actual bill and pool");
            Load(7);
        });
        Wait(() => view.DisplayedPose(ManaPaymentScenario.Spell) != null, () => MoveCard(ManaPaymentScenario.Spell));
        Wait(() => view.ManaJourney is { Payment: false, FundingStatus: ManaFundingStatus.Unknown, Advice: "Cost may change when casting" }, () => {
            Check(lab.State.Viewer!.Zone("Hand").Cards.Single(card => card.VisualId == ManaPaymentScenario.Spell).Selectable
                && view.ManaJourney!.Advice == "Cost may change when casting" && HasText("BASE SPELL COST"),
                "An uncertain funding preview keeps the engine's real manual action reachable instead of claiming the spell cannot be played");
            Check(!view.ManaJourney!.Bounds.Intersects(view.DisplayedPose(ManaPaymentScenario.Dual)!.Value.Bounds),
                "An uncertain cost caption preserves the actual resource face even when it cannot suggest a confident source witness");
            Capture("07-uncertain-manual-route"); Load(8);
        });
        Wait(() => view.ManaJourney is { SourceId: ManaPaymentScenario.ColorSpell, Payment: true }
            && view.DisplayedPose(ManaPaymentScenario.Temple) != null
            && (window == null || lab.State.Viewer!.Zones.SelectMany(zone => zone.Cards).All(card => view.Art(card) != null)
                && view.Art(lab.State.Decision!.Context.Source!.Card!) != null), () => {
            Check(view.ManaJourney!.Symbols.SequenceEqual(["{U}", "{R}"]),
                "A two-color bill stays on the pending paying card before activating a flexible source");
            MoveCard(ManaPaymentScenario.Temple);
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.Temple) && view.Hits.Count(hit => hit.Id == "read-card-action") == 1, () => {
            Capture("08-single-flexible-source"); MoveHit("read-card-action");
        }); Click();
        Wait(() => lab.StageIndex == 9 && !view.Busy && view.ManaColors.Count == 2
            && view.ManaJourney is { SourceId: ManaPaymentScenario.ColorSpell, SourceZone: "Stack" }
            && SettledTapped(ManaPaymentScenario.Temple), () => {
            Check(view.DecisionDock?.RequiredSurface == DecisionRequiredSurface.Source
                && view.ManaJourney!.Symbols.SequenceEqual(["{U}", "{R}"])
                && view.Frame!.Cards.Count(card => CardViews.Identity(card.Card) == ManaPaymentScenario.ColorSpell) == 1
                && view.ManaColors.All(choice => choice.ProducerId == ManaPaymentScenario.Temple),
                "A genuine owned mana-color callback keeps the original pending spell and exact bill while its offered orbs remain attached to the actual producer");
            Check(!view.Hits.Any(hit => hit.Id is "mana-auto" or "mana-cancel" or "confirm" or "cancel" or "open-decision")
                && view.ManaColors.All(choice => !choice.Bounds.Intersects(view.ManaJourney!.Bounds)
                    && !choice.Bounds.Intersects(view.ManaJourney.SourceBounds)) && CaptionClearsSeat() && ProducerStemClearsBill(),
                "The child color choice has no parent payment controls or modal and preserves the paying card, symbols and portrait space");
            var producerBounds = view.DisplayedPose(ManaPaymentScenario.Temple)!.Value.Bounds;
            Check(view.ManaColors.Average(choice => choice.Bounds.Center.X) >= producerBounds.Left
                && view.ManaColors.Average(choice => choice.Bounds.Center.X) <= producerBounds.Right,
                "The color group is centered on its actual tapped producer, rather than visually attributing the choice to a neighboring land");
            previousManaColor = view.Hits.Single(hit => hit.Id == "mana-color:11");
            beforeColorChoiceReplies = lab.ManaPaymentReplies.Count;
            Capture("09-color-at-producer"); MoveHit("mana-color:11");
        });
        Step(() => { }); Step(() => {
            Check(lab.StageIndex == 9 && lab.ManaPaymentReplies.Count == beforeColorChoiceReplies
                && view.ManaColors.Select(choice => choice.Mana).SequenceEqual(["{U}", "{R}"]),
                "Hovering a current mana-color orb previews its exact offered symbol without selecting it or spending mana");
            var hoveredChoice = view.Hits.Single(hit => hit.Id == "mana-color:11");
            Check(previousManaColor != null && hoveredChoice.Scope == previousManaColor.Scope
                && hoveredChoice.Bounds == previousManaColor.Bounds
                && view.HitAt(previousManaColor.Bounds.Center)?.Id == previousManaColor.Id,
                "The first exposed child mana-color target keeps its exact bounds and owns its original pointer position across hover, without reacquiring the target before clicking");
            Capture("10-hover-red-choice");
        }); Click();
        Wait(() => lab.StageIndex == 10 && !view.Busy && view.ManaJourney?.Symbols.SequenceEqual(["{U}"]) == true, () => {
            Check(lab.ManaPaymentReplies[^1] is ChooseOptions { Choices: var picked } && picked.SequenceEqual([11])
                && view.ManaJourney!.SourceId == ManaPaymentScenario.ColorSpell && view.ManaColors.Count == 0
                && view.Hits.Any(hit => hit.Id == "mana-auto")
                && view.Frame!.Cards.Count(card => CardViews.Identity(card.Card) == ManaPaymentScenario.ColorSpell) == 1,
                "Clicking red sends its current offered index directly, retires the child orbs and restores the same spell's exact remaining blue bill");
            Check(previousManaColor != null && !view.Activate(previousManaColor)
                && lab.ManaPaymentReplies.Count == beforeColorChoiceReplies + 1,
                "A retained color-orb gesture cannot answer the replacement payment scope");
            Capture("11-red-paid-blue-remains"); MoveCard(ManaPaymentScenario.Island);
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.Island) && view.Hits.Any(hit => hit.Id == "read-card-action"), () => MoveHit("read-card-action")); Click();
        Wait(() => lab.StageIndex == 11 && !view.Busy && SettledTapped(ManaPaymentScenario.Island), () => {
            Check(view.ManaJourney == null && view.Match!.Stack.Single().Card?.VisualId == ManaPaymentScenario.ColorSpell
                && lab.ManaPaymentReplies.Count == 3 && lab.ManaPaymentReplies.Count(reply => reply is ChooseOptions) == 1,
                "The remaining blue source turns and the same paid spell reaches the stack after one activation, one scoped color choice and one final source activation");
            Capture("12-both-colors-paid"); Load(12);
        });
        Wait(() => view.ManaJourney is { SourceId: ManaPaymentScenario.ConvokeSpell }
            && view.DisplayedPose(ManaPaymentScenario.ConvokeOne) != null
            && (window == null || lab.State.Viewer!.Zones.SelectMany(zone => zone.Cards).All(card => view.Art(card) != null)
                && view.Art(lab.State.Decision!.Context.Source!.Card!) != null), () => {
            Check(view.ManaJourney!.Symbols.SequenceEqual(["{1}", "{G}"])
                && view.Hits.Any(hit => hit.Id == "confirm" && hit.Intent is MatchIntent.ConfirmDecision)
                && !view.Hits.Any(hit => hit.Id is "mana-auto" or "mana-cancel"),
                "An optional contribution choice keeps the exact remaining bill on the pending spell and preserves the current Done action before the full cost is covered");
            Capture("13-convoke-cost-selection"); MoveCard(ManaPaymentScenario.ConvokeOne);
        }); Click();
        Wait(() => lab.StageIndex == 13 && !view.Busy && view.ManaJourney?.Symbols.SequenceEqual(["{1}"]) == true, () => {
            Check(lab.ManaPaymentReplies[^1] is SelectCard
                && lab.State.Viewer!.Zone("Battlefield").Cards.Single(card => card.VisualId == ManaPaymentScenario.ConvokeOne) is { Highlighted: true, Tapped: false }
                && view.ManaJourney!.SourceId == ManaPaymentScenario.ConvokeSpell,
                "Selecting a current highlighted creature marks its contribution and shrinks the same spell's bill without prematurely tapping the creature");
            Capture("14-contribution-chosen"); MoveCard(ManaPaymentScenario.ConvokeTwo);
        }); Click();
        Wait(() => lab.StageIndex == 14 && !view.Busy && view.ManaJourney is { Parts.IsEmpty: true }
            && view.Hits.Any(hit => hit.Id == "confirm"), () => {
            Check(view.Frame!.Drawing!.Commands.OfType<Mana.Renderer.DrawCommand.Text>().Any(text => text.Value == "COST COVERED")
                && view.Hits.Single(hit => hit.Id == "confirm").Bounds.Height >= 40
                && lab.State.Viewer!.Zone("Battlefield").Cards.All(card => card.Highlighted && !card.Tapped)
                && !view.Hits.Any(hit => hit.Id is "mana-auto" or "mana-cancel") && CaptionClearsSeat(),
                "Exact zero contributions display Cost covered and a clear current Done gesture while preserving selection marks and the untapped creatures");
            Check(GameCommandPermissions.Allows(lab.State, new CompleteSelection(lab.State.Id, lab.State.Decision!.Id))
                && !GameCommandPermissions.Allows(lab.State, new PayMana(lab.State.Id, lab.State.Decision.Id)),
                "The covered-cost surface answers only the current entity-selection continuation, never a parent PayMana input");
            Capture("15-convoke-cost-covered"); MoveHit("confirm");
        }); Click();
        Wait(() => lab.StageIndex == 15 && !view.Busy && SettledTapped(ManaPaymentScenario.ConvokeOne)
            && SettledTapped(ManaPaymentScenario.ConvokeTwo), () => {
            Check(view.ManaJourney == null && view.Match!.Stack.Single().Card?.VisualId == ManaPaymentScenario.ConvokeSpell
                && lab.ManaPaymentReplies.Count == 3 && lab.ManaPaymentReplies[^1] is CompleteSelection,
                "The actual current Done gesture commits the authored contribution selection, turns both creatures and continues the same card to the stack");
            Capture("16-convoke-committed"); Load(12);
        });
        Wait(() => view.ManaJourney is { SourceId: ManaPaymentScenario.ConvokeSpell }
            && lab.StageIndex == 12 && !view.Busy, () => MoveCard(ManaPaymentScenario.ConvokeTwo)); Click();
        Wait(() => lab.StageIndex == 16 && !view.Busy, () => {
            Check(view.ManaJourney?.Symbols.SequenceEqual(["{1}"]) == true
                && lab.State.Viewer!.Zone("Battlefield").Cards.Single(card => card.VisualId == ManaPaymentScenario.ConvokeTwo) is { Highlighted: true, Tapped: false },
                "Either offered creature can contribute first, reducing the same spell's exact bill without tapping before Done");
            Capture("17-other-contributor-first"); MoveCard(ManaPaymentScenario.ConvokeTwo);
        }); Click();
        Wait(() => lab.StageIndex == 12 && !view.Busy, () => {
            Check(view.ManaJourney?.Symbols.SequenceEqual(["{1}", "{G}"]) == true
                && lab.State.Viewer!.Zone("Battlefield").Cards.All(card => !card.Highlighted && !card.Tapped),
                "Clicking a selected contributor undoes its contribution and restores the exact unpaid symbols");
            MoveCard(ManaPaymentScenario.ConvokeTwo);
        }); Click();
        Wait(() => lab.StageIndex == 16 && !view.Busy, () => MoveCard(ManaPaymentScenario.ConvokeOne)); Click();
        Wait(() => lab.StageIndex == 14 && !view.Busy, () => {
            Check(view.ManaJourney is { Parts.IsEmpty: true }
                && lab.State.Viewer!.Zone("Battlefield").Cards.All(card => card.Highlighted && !card.Tapped),
                "Choosing the same contributors in reverse order reaches the identical covered bill and untapped selection");
            MoveCard(ManaPaymentScenario.ConvokeOne);
        }); Click();
        Wait(() => lab.StageIndex == 16 && !view.Busy, () => MoveHit("confirm")); Click();
        Wait(() => lab.StageIndex == 19 && !view.Busy && SettledTapped(ManaPaymentScenario.ConvokeTwo)
            && view.ManaJourney?.Symbols.SequenceEqual(["{1}"]) == true, () => {
            Check(view.Match!.Stack.IsEmpty && lab.State.Decision?.Payload is PaymentPayload
                && lab.State.Viewer!.Zone("Battlefield").Cards.Single(card => card.VisualId == ManaPaymentScenario.ConvokeOne) is { Tapped: false, Highlighted: false }
                && !view.Hits.Any(hit => hit.Id == "mana-cancel"),
                "Done before zero commits only the chosen contribution and retains a real remaining-payment checkpoint before the spell can reach the stack");
            Capture("18-optional-stop-remaining-payment"); MoveCard(ManaPaymentScenario.ConvokeOne);
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.ConvokeOne) && view.Hits.Any(hit => hit.Id == "read-card-action"), () => MoveHit("read-card-action")); Click();
        Wait(() => lab.StageIndex == 15 && !view.Busy && SettledTapped(ManaPaymentScenario.ConvokeOne)
            && SettledTapped(ManaPaymentScenario.ConvokeTwo), () => {
            Check(view.ManaJourney == null && view.Match!.Stack.Single().Card?.VisualId == ManaPaymentScenario.ConvokeSpell
                && lab.ManaPaymentReplies.Count == 7 && lab.ManaPaymentReplies[^1] is UseOfferedAction,
                "After an early Done, the remaining untapped creature's current mana action pays the final generic bill before the same spell reaches the stack");
            Capture("19-remaining-source-paid"); Load(12);
        });
        Wait(() => lab.StageIndex == 12 && !view.Busy && view.Hits.Any(hit => hit.Id == "confirm"), () => MoveHit("confirm")); Click();
        Wait(() => lab.StageIndex == 17 && !view.Busy && view.ManaJourney?.Symbols.SequenceEqual(["{1}", "{G}"]) == true, () => {
            Check(view.Match!.Stack.IsEmpty && lab.State.Decision?.Payload is PaymentPayload
                && lab.State.Viewer!.Zone("Battlefield").Cards.All(card => !card.Tapped && !card.Highlighted)
                && view.Hits.Any(hit => hit.Id == "mana-auto"),
                "Done with no contributors preserves the entire exact bill and both untapped mana sources instead of treating optional contribution as automatic payment");
            Capture("20-no-contribution-payment"); MoveCard(ManaPaymentScenario.ConvokeOne);
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.ConvokeOne) && view.Hits.Any(hit => hit.Id == "read-card-action"), () => MoveHit("read-card-action")); Click();
        Wait(() => lab.StageIndex == 18 && !view.Busy && SettledTapped(ManaPaymentScenario.ConvokeOne)
            && view.ManaJourney?.Symbols.SequenceEqual(["{1}"]) == true, () => {
            Check(view.Match!.Stack.IsEmpty
                && lab.State.Viewer!.Zone("Battlefield").Cards.Single(card => card.VisualId == ManaPaymentScenario.ConvokeTwo).Tapped == false,
                "A current green mana action pays only the colored shard of the full remaining bill and leaves the other creature available for generic mana");
            Capture("21-first-mana-source-paid"); MoveCard(ManaPaymentScenario.ConvokeTwo);
        }); Click();
        Wait(() => ReaderReady(ManaPaymentScenario.ConvokeTwo) && view.Hits.Any(hit => hit.Id == "read-card-action"), () => MoveHit("read-card-action")); Click();
        Wait(() => lab.StageIndex == 15 && !view.Busy && SettledTapped(ManaPaymentScenario.ConvokeOne)
            && SettledTapped(ManaPaymentScenario.ConvokeTwo), () => {
            Check(view.ManaJourney == null && view.Match!.Stack.Single().Card?.VisualId == ManaPaymentScenario.ConvokeSpell
                && lab.ManaPaymentReplies.Count == 3 && lab.ManaPaymentReplies[0] is CompleteSelection
                && lab.ManaPaymentReplies.Skip(1).All(reply => reply is UseOfferedAction),
                "Skipping optional contributions then using two current mana actions pays the full bill before continuing the same card to the stack");
            Capture("22-no-contribution-fully-paid"); Save(null); finished = true; window?.Exit();
        });
    }

    private bool ReaderReady(string id) => view.DisplayedPose(id) is { Size.X: >= 300 } pose
        && view.Frame!.Cards.Any(card => card.Id == id && card.Focused && Vector2.Distance(card.Display.Center, (card.ReaderTarget ?? card.Rest).Center) < 2);
    private bool HasText(string value) => view.Frame!.Drawing!.Commands.OfType<Mana.Renderer.DrawCommand.Text>().Any(text => text.Value == value);
    internal static bool PoolReadingIsolated(TableApplication.Probe view) => view.Overlay == "mana"
        && view.Hits.Count(hit => hit.Intent is MatchIntent.CloseView) == 1
        && view.Hits.All(hit => hit.Intent is UiIntent.NoInteraction or MatchIntent.CloseView);

    // Observe actual control paint and hits, independently of reader placement.
    // Canvas.Panel paints its shadow two pixels right and five pixels down.
    internal static (bool Clear, bool FooterOwnsCenter, bool PhaseOwnCenters,
        Microsoft.Xna.Framework.Rectangle FooterPaint, Microsoft.Xna.Framework.Rectangle PhaseArc) ReaderControlGeometry(TableApplication.Probe view)
    {
        if (view.Frame is not { Scene: { } scene } frame || view.Match is not { } state
            || frame.Hits.SingleOrDefault(hit => hit.Id == "read-card-rules") is not { } footer
            || frame.Drawing.Commands.OfType<Mana.Renderer.DrawCommand.Panel>().FirstOrDefault(command => command.Bounds == footer.Bounds) is not { } panel)
            return (false, false, false, default, default);
        var phases = frame.Hits.Where(hit => hit.Id.StartsWith("phase-stop:", StringComparison.Ordinal)).ToArray();
        if (phases.Length == 0) return (false, false, false, default, default);
        var paint = Microsoft.Xna.Framework.Rectangle.Union(footer.Bounds,
            new(panel.Bounds.X + 2, panel.Bounds.Y + 5, panel.Bounds.Width, panel.Bounds.Height));
        var arc = scene.Seat(state.ViewerId).Geometry.TurnControls.ArcBounds;
        var occupied = frame.Cards.Select(card => card.Display.Bounds)
            .Concat(frame.Hits.Where(hit => hit.Id == "read-card-action" || hit.Id == "source-actions-surface"
                || hit.Id.StartsWith("source-action", StringComparison.Ordinal) || hit.Id.StartsWith("source-placement:", StringComparison.Ordinal)
                || hit.Id.StartsWith("optional-payment-reset:", StringComparison.Ordinal) || hit.Id.StartsWith("mana-pool:", StringComparison.Ordinal))
                .Select(hit => hit.Bounds))
            .Concat(view.ManaSources.SelectMany(source => new[] { source.Bounds, source.OutputBounds }))
            .Append(view.ManaJourney?.Bounds ?? default).Append(arc).Where(bounds => !bounds.IsEmpty);
        bool clear = new Microsoft.Xna.Framework.Rectangle(0, 0, 1600, frame.DesignHeight).Contains(paint)
            && occupied.All(bounds => !paint.Intersects(bounds));
        return (clear, view.HitAt(footer.Bounds.Center)?.Id == footer.Id
                && view.HitAt(footer.Bounds.Center)?.Intent is MatchIntent.FlipReaderText,
            phases.All(phase => view.HitAt(phase.Bounds.Center)?.Id == phase.Id
                && view.HitAt(phase.Bounds.Center)?.Intent is MatchIntent.TogglePhaseStop), paint, arc);
    }

    internal static bool ReaderShowsRules(TableApplication.Probe view) => view.Frame is { } frame
        && frame.Cards.SingleOrDefault(card => card.Focused) is { } reader
        && new[] { "Flash", "Flying" }.All(value => frame.Drawing.Commands.OfType<Mana.Renderer.DrawCommand.Text>()
            .Any(text => text.Value == value && reader.Display.Bounds.Contains(text.X, text.Y)));

    internal static (bool Clear, bool CoveredTargetsRetired, int CoveredPlans, bool UncoveredVisible) ReaderSeatReadoutGeometry(TableApplication.Probe view)
    {
        if (view.Frame is not { } frame || frame.Cards.SingleOrDefault(card => card.Focused) is not { } reader)
            return (false, false, 0, false);
        var surfaces = ReaderOcclusionSurfaces(view);
        var covered = view.ReadoutPlans.Values.Where(plan => plan.Pieces.Any(piece => surfaces.Any(piece.Intersects))).ToArray();
        bool retired = covered.All(plan => frame.Hits.All(hit => hit.Id != "focus:" + plan.PlayerId
            && hit.Id != "player-counters:" + plan.PlayerId && !hit.Id.StartsWith("player-state:" + plan.PlayerId + ":", StringComparison.Ordinal)
            && hit.Id != "player-state-more:" + plan.PlayerId));
        bool uncoveredVisible = view.ReadoutPlans.Values.Except(covered).Any(plan => plan.Pieces.Any(view.SeatReadouts.Contains));
        return (view.SeatReadouts.All(bounds => surfaces.All(surface => !surface.Intersects(bounds))), retired, covered.Length, uncoveredVisible);
    }

    private static Microsoft.Xna.Framework.Rectangle[] ReaderOcclusionSurfaces(TableApplication.Probe view)
    {
        if (view.Frame is not { } frame || frame.Cards.SingleOrDefault(card => card.Focused) is not { } reader) return [];
        var body = new Mana.Renderer.CardPaintGeometry(reader.Display);
        return frame.Hits.Where(hit => hit.Id is "battlefield-reader-state" or "source-actions-surface" or "read-card-rules")
            .Select(hit => hit.Id == "battlefield-reader-state" ? hit.Bounds : Microsoft.Xna.Framework.Rectangle.Union(hit.Bounds,
                new(hit.Bounds.X + 2, hit.Bounds.Y + 5, hit.Bounds.Width, hit.Bounds.Height)))
            .Append(body.Backing.Bounds).Append(body.Shadow.Bounds).ToArray();
    }

    internal static object ReaderControlFacts(TableApplication.Probe view, int replies, string artworkSource = "none")
    {
        var frame = view.Frame;
        var geometry = ReaderControlGeometry(view);
        return new { frame = frame?.Observe(), state = view.Match, currentJourney = view.ManaJourney,
            geometry.Clear, geometry.FooterOwnsCenter, geometry.PhaseOwnCenters, geometry.FooterPaint, geometry.PhaseArc, replies, artworkSource,
            cards = frame?.Cards.Select(card => new { card.Id, card.Zone, card.Card.Key, card.Focused, bounds = card.Display.Bounds, card.ReaderTarget }).ToArray(),
            panels = frame?.Drawing.Commands.OfType<Mana.Renderer.DrawCommand.Panel>().Select(panel => panel.Bounds).ToArray(),
            sources = view.ManaSources.ToArray(), hits = frame?.Hits.Select(hit => new { hit.Id, hit.Bounds,
                intent = hit.Intent.GetType().Name, centerHit = view.HitAt(hit.Bounds.Center)?.Id }).ToArray() };
    }

    // Read the current rendered tokens and physical context, independently of
    // the expansion's placement rule. These sparse authored frames are not a
    // guarantee that a fully packed table always contains a clear region.
    internal static bool PoolReadingClearsContext(TableApplication.Probe view, int playerId = 0)
    {
        if (view.Frame is not { Scene: { } scene } frame || view.Match is not { } state
            || view.ManaPoolDetail is not { } detail || detail.Parts.Length < 6) return false;
        var selected = state.Players.SingleOrDefault(player => player.Id == playerId && PublicResources.ManaTotal(player) == detail.Total
            && PublicResources.Mana(player, includeEmpty: true).Select(part => (part.Key, part.Name, Amount: part.Amount.ToString()))
                .SequenceEqual(detail.Parts.Select(part => (part.Key, part.Name, part.Amount))));
        if (selected == null) return false;
        var viewport = new Microsoft.Xna.Framework.Rectangle(0, 0, 1600, view.DesignHeight);
        var obstacles = frame.Cards.Select(card => card.Display.Bounds).ToList();
        if (view.ManaJourney is { } bill) { obstacles.Add(bill.Bounds); obstacles.Add(bill.SourceBounds); }
        obstacles.AddRange(view.ManaSources.SelectMany(source => new[] { source.Bounds, source.OutputBounds }));
        foreach (var player in state.Players) {
            var hero = scene.Seat(player.Id).Geometry.Hero;
            obstacles.Add(new((int)hero.X - 58, (int)hero.Y - 58, 116, 116));
            obstacles.AddRange(scene.Seat(player.Id).Geometry.TurnControls.Reservations);
            if (player.Id != selected.Id && view.ManaPoolBadge(player.Id) is { } other) obstacles.Add(other.Bounds);
        }
        var texts = frame.Drawing.Commands.OfType<Mana.Renderer.DrawCommand.Text>().ToArray();
        var metrics = new Mana.Renderer.TextMetrics();
        bool Fits(Mana.Renderer.DrawCommand.Text text, Microsoft.Xna.Framework.Rectangle? token = null) {
            var measured = metrics.TextSize(text.Value!, text.Size, text.Width, text.MaxLines, text.Bold, frame.Drawing.TextScale);
            var bounds = new Microsoft.Xna.Framework.Rectangle(text.X, text.Y, measured.X, measured.Y);
            return metrics.TextWidth(text.Value!, text.Size, text.Bold, frame.Drawing.TextScale) <= text.Width
                && viewport.Contains(bounds) && (token == null || token.Value.Contains(bounds));
        }
        var anchor = scene.Seat(selected.Id).Geometry.Hero;
        return texts.Any(text => text.Value == "Unspent mana" && Fits(text))
            && !texts.Any(text => text.Value == PublicResources.ManaDetail || text.Value?.Contains("READ ONLY") == true || text.Value?.Contains("CURRENT POOL") == true)
            && detail.Parts.All(part => viewport.Contains(part.Bounds) && part.MeasuredWidth <= part.AvailableWidth
                && Vector2.Distance(part.Bounds.Center.ToVector2(), anchor) < 500
                && obstacles.Where(area => !area.IsEmpty).All(area => !area.Intersects(part.Bounds))
                && texts.Any(text => text.Value == part.Name && Fits(text, part.Bounds))
                && texts.Any(text => text.Value == part.Amount && Fits(text, part.Bounds)))
            && detail.Parts.SelectMany((part, index) => detail.Parts.Skip(index + 1).Select(other => (part, other)))
                .All(pair => !pair.part.Bounds.Intersects(pair.other.Bounds));
    }
    internal static bool PoolCaptionClearsPayment(TableApplication.Probe view, string heading, string guidance,
        out Microsoft.Xna.Framework.Rectangle caption)
    {
        caption = Microsoft.Xna.Framework.Rectangle.Empty;
        if (view.Frame?.Drawing is not { } drawing) return false;
        var lines = drawing.Commands.Select((command, index) => (Command: command, Index: index))
            .Where(item => item.Command is Mana.Renderer.DrawCommand.Text text && (text.Value == heading || text.Value == guidance)).ToArray();
        if (lines.Length != 2) return false;
        var metrics = new Mana.Renderer.TextMetrics();
        var textBounds = lines.Select(item => {
            var text = (Mana.Renderer.DrawCommand.Text)item.Command;
            var size = metrics.TextSize(text.Value!, text.Size, text.Width, text.MaxLines, text.Bold, drawing.TextScale);
            return new Microsoft.Xna.Framework.Rectangle(text.X, text.Y, size.X, size.Y);
        }).Aggregate(Microsoft.Xna.Framework.Rectangle.Union);
        // Read the actual painted backing, rather than reconstructing the
        // production placement algorithm or checking only the text's origin.
        var backing = drawing.Commands.Take(lines.Min(item => item.Index)).OfType<Mana.Renderer.DrawCommand.Rounded>()
            .LastOrDefault(item => item.Bounds.Contains(textBounds));
        if (backing == null) return false;
        caption = backing.Bounds;
        var protectedAreas = view.ManaSources.SelectMany(source => new[] { source.Bounds, source.OutputBounds }).ToList();
        if (view.ManaJourney is { } bill) { protectedAreas.Add(bill.Bounds); protectedAreas.Add(bill.SourceBounds); }
        if (view.Match is { } state) foreach (var player in state.Players)
            if (view.ManaPoolBadge(player.Id) is { } pool) protectedAreas.Add(pool.Bounds);
        var area = caption;
        return area.X >= 0 && area.Y >= 0 && area.Right <= 1600 && area.Bottom <= view.DesignHeight
            && protectedAreas.Where(bounds => !bounds.IsEmpty).All(bounds => !area.Intersects(bounds));
    }
    private bool SettledTapped(string id) => view.Frame!.Cards.FirstOrDefault(card => card.Id == id) is { Focused: false } card
        && Math.Abs(MathHelper.WrapAngle(card.Display.Angle - card.Rest.Angle)) < .01f
        && Vector2.Distance(card.Display.Size, card.Rest.Size) < 1;
    private bool ProducerStemClearsBill()
    {
        var source = view.DisplayedPose(ManaPaymentScenario.Temple)!.Value;
        var area = view.DecisionPanelBounds;
        var end = new Mana.Renderer.Pose(area.Center.ToVector2(), area.Size.ToVector2()).EdgeToward(source.Center, 5);
        var start = source.EdgeToward(end, 5);
        return Enumerable.Range(0, 65).All(step => !view.ManaJourney!.Bounds.Contains(Vector2.Lerp(start, end, step / 64f)));
    }
    private bool CaptionClearsSeat()
    {
        if (view.ManaJourney is not { } journey) return false;
        var seat = view.Frame!.Scene!.Seat(view.Match!.ViewerId).Geometry;
        var hero = seat.Hero;
        var portrait = new Microsoft.Xna.Framework.Rectangle((int)hero.X - 58, (int)hero.Y - 58, 116, 116);
        var pool = view.ManaPoolBadge(view.Match.ViewerId)?.Bounds ?? default;
        bool clear = !seat.TurnControls.Reservations.Any(area => area.Intersects(journey.Bounds))
            && !portrait.Intersects(journey.Bounds) && !pool.Intersects(journey.Bounds);
        // Retain the first concrete disagreement with the former test-only
        // reconstruction. The assertion consumes the exact prepared controls
        // used by production paint and hits, including its explicit priority rail.
        var reconstructed = Mana.Renderer.TurnControlLayout.For(hero);
        if (!clear || !reconstructed.Reservations.SequenceEqual(seat.TurnControls.Reservations)) {
            string path = Path.Combine(view.Profile, "caption-seat-clearance-first.json");
            if (!File.Exists(path)) using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                JsonSerializer.Serialize(stream, new {
                    lab.StageIndex, view.Now, viewport, view.TextScale, journey.SourceId, journey.SourceZone, journey.Bounds,
                    seat.PlayerId, hero, portrait, pool,
                    preparedPriority = seat.TurnControls.PriorityArea,
                    preparedReservations = seat.TurnControls.Reservations.ToArray(),
                    reconstructedPriority = reconstructed.PriorityArea,
                    reconstructedReservations = reconstructed.Reservations.ToArray(),
                    preparedCollisions = seat.TurnControls.Reservations.Where(area => area.Intersects(journey.Bounds)).ToArray(),
                    reconstructedCollisions = reconstructed.Reservations.Where(area => area.Intersects(journey.Bounds)).ToArray(),
                    clear, portraitClear = !portrait.Intersects(journey.Bounds), poolClear = !pool.Intersects(journey.Bounds),
                    currentHits = view.Hits.Where(hit => hit.Id.StartsWith("phase-stop:", StringComparison.Ordinal)
                        || hit.Id is "confirm" or "cancel" or "priority-auto" or "priority-hold")
                        .Select(hit => new { hit.Id, hit.Bounds }).ToArray(),
                    scope = "First current source caption versus actual prepared seat controls and former test-only reconstruction; no exclusion of portrait, mana or phase reservations."
                }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true });
        }
        return clear;
    }
    private void Load(int stage) { recordedReplies.AddRange(lab.ManaPaymentReplies); lab.Replay(stage); view.Accept(lab.State); Move(new(12, 65)); }
    private float Scale => Math.Min(viewport.X / 1600f, viewport.Y / (float)view.DesignHeight);
    private Point Pixel(Vector2 logical) => new((int)MathF.Round((viewport.X - 1600 * Scale) / 2 + logical.X * Scale),
        (int)MathF.Round((viewport.Y - view.DesignHeight * Scale) / 2 + logical.Y * Scale));
    private void Move(Point point) => mouse = new(point.X, point.Y, 0, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released);
    private void MoveCard(string id) => Move(Pixel(view.DisplayedPose(id)!.Value.Center));
    private void MoveHit(string id) => Move(Pixel(view.Hits.Last(hit => hit.Id == id).Bounds.Center.ToVector2()));
    private void Step(Action action) => steps.Enqueue((null, action));
    private void Wait(Func<bool> ready, Action action) => steps.Enqueue((ready, action));
    private void Click() { Step(() => mouse = new(mouse.X, mouse.Y, 0, ButtonState.Pressed, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released)); Step(() => Move(new(mouse.X, mouse.Y))); }
    private void Check(bool passed, string description) { if (!passed) throw new InvalidOperationException(description); checks.Add(description); }
    private void Capture(string name)
    {
        observations.Add(new { name, lab.StageIndex, view.ManaJourney, sources = view.ManaSources.ToArray(), colors = view.ManaColors.ToArray(), view.Now,
            artworkSource = ArtworkSource, realArtwork = RealArtwork, physicalWindow = window != null });
        if (window == null) return;
        using var stream = File.Create(Path.Combine(view.Profile, name + ".png")); window.Surface.SaveAsPng(stream, window.Surface.Width, window.Surface.Height);
        window.CaptureWindow(Path.Combine(view.Profile, name + "-window.png"));
    }
    private void Save(string? error)
    {
        object? failure = null;
        if (error != null) {
            var frame = view.Frame;
            var metrics = new Mana.Renderer.TextMetrics();
            failure = new {
                lab.StageIndex, view.Now, view.Overlay, view.Busy, view.NeedsRecovery, viewport, state = view.Match,
                frame = frame?.Observe(), currentManaJourney = view.ManaJourney,
                detail = view.ManaPoolDetail is { } detail ? detail with { Parts = detail.Parts.ToArray() } : null,
                sources = view.ManaSources.ToArray(), colors = view.ManaColors.ToArray(),
                cards = frame?.Cards.Select(card => new { card.Id, card.Zone, card.Card.Key, card.Focused,
                    bounds = card.Display.Bounds, card.ReaderTarget }).ToArray(),
                hits = view.Hits.Select(hit => new { hit.Id, hit.Bounds, intent = hit.Intent.GetType().Name }).ToArray(),
                texts = frame is { } currentFrame ? currentFrame.Drawing.Commands.OfType<Mana.Renderer.DrawCommand.Text>().Select(text => {
                    var measured = metrics.TextSize(text.Value ?? "", text.Size, text.Width, text.MaxLines, text.Bold, currentFrame.Drawing.TextScale);
                    return new { text.Value, text.X, text.Y, text.Width, text.Size, text.MaxLines, text.Bold,
                        currentFrame.Drawing.TextScale, bounds = new Microsoft.Xna.Framework.Rectangle(text.X, text.Y, measured.X, measured.Y),
                        naturalWidth = metrics.TextWidth(text.Value ?? "", text.Size, text.Bold, currentFrame.Drawing.TextScale) };
                }).ToArray() : null,
                seats = frame?.Scene is { } scene && view.Match is { } state ? state.Players.Select(player => {
                    var geometry = scene.Seat(player.Id).Geometry;
                    var hero = geometry.Hero;
                    return new { player.Id, hero, portrait = new Microsoft.Xna.Framework.Rectangle((int)hero.X - 58, (int)hero.Y - 58, 116, 116),
                        controls = geometry.TurnControls.Reservations.ToArray(),
                        preparedPriority = geometry.TurnControls.PriorityArea,
                        reconstructedControls = Mana.Renderer.TurnControlLayout.For(hero).Reservations.ToArray(),
                        badge = view.ManaPoolBadge(player.Id) is { } badge ? badge with { Parts = badge.Parts.ToArray() } : null };
                }).ToArray() : null,
                poolReadingClearsContext = PoolReadingClearsContext(view), poolReadingIsolated = PoolReadingIsolated(view)
            };
        }
        File.WriteAllText(Path.Combine(view.Profile, "mana-payment-results.json"), JsonSerializer.Serialize(new {
            passed = error == null, error, checks, observations, currentManaJourney = view.ManaJourney, currentManaColors = view.ManaColors.ToArray(),
            failure,
            replies = recordedReplies.Concat(lab.ManaPaymentReplies).Select(reply => new {
                kind = reply.GetType().Name, payload = JsonSerializer.SerializeToElement(reply, reply.GetType())
            }).ToArray(),
            scope = "Production pointer/composition journey over authored payment checkpoints, not a rules simulation or human UX approval."
                + (fixtureArt ? " Deterministic fixture pixels do not establish printed-card legibility." : ""),
            physicalWindow = window != null, realArtwork = RealArtwork, artworkSource = ArtworkSource
        }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
    }
    private void Advance()
    {
        if (view.Error.Length > 0) throw new InvalidOperationException(view.Error);
        if (!steps.TryPeek(out var step)) return;
        if (step.Ready?.Invoke() == false) {
            if (view.Now - lastStep > (window == null ? 6 : 30)) throw new TimeoutException("Mana journey did not reach the next real gesture: " + lab.StageIndex);
            return;
        }
        steps.Dequeue(); step.Action(); lastStep = view.Now;
    }
    public void Frame(Texture2D surface)
    {
        try { Advance(); } catch (Exception error) { Capture("failure"); Save(error.ToString()); window?.Exit(); throw; }
    }
}
