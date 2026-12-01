using Mana.Forge;
using System.Text.Json;

namespace Mana.Table;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        try {
            if (AiExperimentCommands.Handles(args)) return AiExperimentCommands.Run(args);
            if (args.Contains(TablePresenceWireChecks.Marker)) return TablePresenceWireChecks.Serve(args);
            if (args.Contains(EncounterStartProtocolProbe.Marker)) return EncounterStartProtocolProbe.Serve(args);
            if (args.Contains(ConfiguredSimulationProtocolProbe.Marker)) return ConfiguredSimulationProtocolProbe.Serve(args);
            if (args.Contains(AutomatedHistoryProtocolProbe.Marker)) return AutomatedHistoryProtocolProbe.Serve(args);
            if (args.Contains(ForgeRequestCancellationProtocolProbe.Marker)) return ForgeRequestCancellationProtocolProbe.Serve(args);
            if (args.Contains(ForgeDiagnosticsProtocolProbe.Marker)) return ForgeDiagnosticsProtocolProbe.Serve(args);
            if (args.Contains(StackAnalysisProtocolProbe.Marker)) return StackAnalysisProtocolProbe.Serve();
            if (args.Contains(OwnedDecisionObservationProtocolProbe.Marker)) return OwnedDecisionObservationProtocolProbe.Serve(args);
            if (args.Contains(AutomatedPriorityProtocolProbe.Marker)) return AutomatedPriorityProtocolProbe.Serve(args);
            if (args.Contains(PriorityResponsesProtocolProbe.Marker)) return PriorityResponsesProtocolProbe.Serve(args);
        } catch (Exception error) {
            Console.Error.WriteLine(error);
            return 1;
        }
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        string? Arg(string name) { int index = Array.IndexOf(args, name); return index >= 0 && index + 1 < args.Length ? args[index + 1] : null; }
        bool testRun = args.Any(a => a is "--smoke" or "--smoke-ai" or "--smoke-ui-ai" or "--smoke-presentation" or "--smoke-ui-interactions" or "--smoke-table-feel" or "--smoke-card-reading" or "--smoke-card-states" or "--smoke-compact-selection" or "--smoke-cleanup" or "--smoke-deck-building" or "--smoke-workshop" or "--smoke-analysis" or "--smoke-workshop-adapter" or "--smoke-analysis-adapter" or "--smoke-deck-tuning" or "--smoke-lobby" or "--smoke-social" or "--smoke-advance" or "--smoke-auto-dock" or "--smoke-action-feedback" or "--smoke-onboarding" or "--smoke-loading" or "--smoke-engine-startup" or "--smoke-deck-import" or "--smoke-priority-abilities");
        testRun |= args.Contains("--smoke-updates");
        testRun |= args.Contains("--smoke-commander-tax");
        testRun |= args.Contains("--smoke-equipment");
        testRun |= args.Contains("--smoke-lobby-ai-seats");
        testRun |= args.Contains("--smoke-lobby-three-player");
        testRun |= args.Contains("--smoke-full-battlefield");
        testRun |= args.Contains("--smoke-hand-placement");
        testRun |= args.Contains("--smoke-allocation");
        testRun |= args.Contains("--smoke-recovery");
        testRun |= args.Contains("--smoke-state-clarity") || args.Contains("--smoke-deck-experience");
        testRun |= args.Contains("--smoke-printings");
        testRun |= args.Contains("--smoke-headless-presentation");
        testRun |= args.Contains("--smoke-canvas-primitives");
        testRun |= args.Contains("--smoke-headless-engine");
        testRun |= args.Contains("--smoke-cooperative-encounter");
        testRun |= args.Contains("--smoke-configured-simulation");
        testRun |= args.Contains("--ai-library-acquisition-journey");
        testRun |= args.Contains("--ai-punisher-choice-journey");
        testRun |= args.Contains("--smoke-ai-team-goldens");
        testRun |= args.Contains("--ai-typed-return-golden");
        testRun |= args.Contains("--smoke-ai-resources");
        testRun |= args.Contains("--smoke-polled-mixed");
        testRun |= args.Contains("--smoke-polled-fanout");
        testRun |= args.Contains("--smoke-polled-mana-output");
        testRun |= args.Contains("--check-polled-fanout-projection");
        testRun |= args.Contains("--smoke-whole-seat-ai");
        testRun |= args.Contains("--reproduce-solo-freeze");
        testRun |= args.Contains("--smoke-progress-recovery");
        testRun |= args.Contains("--replay-ai-decision");
        testRun |= args.Contains("--attachment-owned-checks");
        testRun |= args.Contains("--replay-projection");
        testRun |= args.Contains("--smoke-execution-journey");
        testRun |= args.Contains("--smoke-ai-repeated-cadence");
        testRun |= args.Contains("--smoke-priority-responses");
        testRun |= args.Contains("--smoke-ai-campaign");
        testRun |= args.Contains("--evaluate-ai-release");
        testRun |= args.Contains("--qualify-mixed-game");
        testRun |= args.Contains("--smoke-mana-payment");
        testRun |= args.Contains("--capture-mana-maximum");
        testRun |= args.Contains("--smoke-draw-triggers");
        testRun |= args.Contains("--smoke-cluttered-changes") || args.Contains("--smoke-headless-clutter");
        testRun |= args.Contains("--smoke-priority-flow") || args.Contains("--smoke-headless-priority-flow");
        testRun |= args.Contains("--smoke-audio-settings");
        testRun |= args.Contains("--capture-deck-workspace");
        testRun |= args.Contains("--capture-large-table");
        testRun |= args.Contains("--capture-mill-animation");
        testRun |= args.Contains("--profile-game-time");
        testRun |= args.Contains("--capture-typed-amounts");
        var profile = Arg("--profile") ?? (testRun
            ? Path.Combine(Path.GetTempPath(), "ManaTableNative-tests", Guid.NewGuid().ToString())
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ManaTableNative"));
        Directory.CreateDirectory(profile);
        try {
            if (args.Contains("--smoke-advance")) { AdvanceRegression.RunAsync(profile).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-social")) { SocialRegression.Run(profile); return 0; }
            if (args.Contains("--smoke-canvas-primitives")) {
                var scenario = new InteractionScenarioEngine();
                using var test = new TableWindow(TestTableServices.For(scenario), profile, null, null, initialState: scenario.State);
                test.Window.Position = new Microsoft.Xna.Framework.Point(-32000, -32000);
                test.Automation = new CanvasPrimitiveChecks.Only(test, profile);
                test.Run(); return 0;
            }
            if (args.Contains("--smoke-presentation")) { PresentationSmoke.Run(profile); return 0; }
            if (args.Contains("--smoke-headless-presentation")) { HeadlessPresentationSmoke.Run(profile,
                args.Contains("--presentation-group") ? Arg("--presentation-group") ?? "" : null); return 0; }
            if (args.Contains("--smoke-headless-clutter")) { ClutteredChangesSmoke.RunHeadless(profile); return 0; }
            if (args.Contains("--smoke-headless-priority-flow")) { PriorityFlowSmoke.RunHeadless(profile); return 0; }
            Microsoft.Xna.Framework.Point? size = null;
            if (Arg("--size")?.Split('x') is { Length: 2 } dimensions && int.TryParse(dimensions[0], out int width) && int.TryParse(dimensions[1], out int height)) size = new(Math.Clamp(width, 800, 3840), Math.Clamp(height, 450, 2160));
            if (args.Contains("--capture-large-table")) { LargeTableCapture.Run(profile, size, Arg("--art-cache"), Arg("--capture-view") ?? "table", args.Contains("--fixture-art"), args.Contains("--enlarged-text")); return 0; }
            if (args.Contains("--capture-mill-animation")) { MillAnimationCapture.Run(profile, size, Arg("--art-cache"), args.Contains("--reduced-motion")); return 0; }
            if (args.Contains("--capture-typed-amounts")) { TypedAmountCapture.Run(profile, size, Arg("--art-cache"), args.Contains("--enlarged-text")); return 0; }
            if (args.Contains("--smoke-updates")) { UpdateSmoke.Run(profile, size); return 0; }
            if (args.Contains("--smoke-cluttered-changes")) { ClutteredChangesSmoke.Run(profile, size); return 0; }
            if (args.Contains("--smoke-priority-flow")) { PriorityFlowSmoke.Run(profile, size); return 0; }
            if (args.Contains("--smoke-recovery")) { RecoverySmoke.Run(profile, size); return 0; }
            if (args.Contains("--smoke-state-clarity")) { StateClaritySmoke.Run(profile, size); return 0; }
            if (args.Contains("--smoke-hand-placement")) { HandPlacementSmoke.Run(profile, size, Arg("--art-cache")); return 0; }
            if (args.Contains("--smoke-allocation")) { AllocationSmoke.Run(profile, size); return 0; }
            if (args.Contains("--capture-mana-maximum")) { ManaMaximumPresentationChecks.Capture(profile, size); return 0; }
            if (args.Contains("--smoke-mana-payment")) {
                if (args.Contains("--headless")) ManaPaymentSmoke.RunHeadless(profile, (passed, description) => {
                    if (!passed) throw new InvalidOperationException(description);
                });
                else ManaPaymentSmoke.Run(profile, size, args.Contains("--fixture-art"));
                return 0;
            }
            if (args.Contains("--smoke-draw-triggers")) {
                if (args.Contains("--headless")) DrawTriggersSmoke.RunHeadless(profile, (passed, description) => {
                    if (!passed) throw new InvalidOperationException(description);
                });
                else DrawTriggersSmoke.Run(profile, size);
                return 0;
            }
            if (args.Contains("--smoke-onboarding")) { OnboardingSmoke.Run(profile, size); return 0; }
            if (args.Contains("--smoke-audio-settings")) { AudioSettingsSmoke.Run(profile, size); return 0; }
            if (args.Contains("--smoke-loading")) { LoadingSmoke.Run(profile, size); return 0; }
            if (args.Contains("--smoke-full-battlefield")) { FullBattlefieldSmoke.Run(profile, size, args.Contains("--real-art"), args.Contains("--readable-crowd"), Arg("--art-cache")); return 0; }
            if (args.Contains("--smoke-commander-tax")) {
                var scenario = new InteractionScenarioEngine(); scenario.Present(PresentationSmoke.CommanderTaxExample());
                using var test = new TableWindow(TestTableServices.For(scenario), profile, null, null, size, initialState: scenario.State,
                    artSource: new CommanderTaxSmoke.CostReadableArtFixture());
                test.Automation = new CommanderTaxSmoke(test.TestPort, scenario);
                test.Run(); return 0;
            }
            if (args.Contains("--smoke-equipment")) { EquipmentSmoke.Run(profile, size); return 0; }
            if (args.Contains("--smoke-auto-dock")) {
                var scenario = new InteractionScenarioEngine(); scenario.Present(PresentationSmoke.Example());
                using var test = new TableWindow(TestTableServices.For(scenario), profile, null, "controlled-frames", size, initialState: scenario.State);
                test.Automation = new AutoDockSmoke(test.TestPort, scenario);
                test.Run(); return 0;
            }
            if (args.Contains("--smoke-priority-abilities")) {
                var scenario = new InteractionScenarioEngine(); scenario.Present(PriorityAbilitySmoke.Example());
                using var test = new TableWindow(TestTableServices.For(scenario), profile, null, null, size, initialState: scenario.State,
                    artSource: new CardReadingArtFixture(Arg("--art-cache")));
                if (args.Contains("--test-offscreen")) test.Window.Position = new Microsoft.Xna.Framework.Point(-32000, -32000);
                test.Automation = new PriorityAbilitySmoke(test.TestPort, scenario);
                test.Run(); return 0;
            }
            if (args.Contains("--smoke-action-feedback")) {
                var scenario = new InteractionScenarioEngine(); scenario.Present(PresentationSmoke.Example());
                using var test = new TableWindow(TestTableServices.For(scenario), profile, null, null, size, initialState: scenario.State,
                    artSource: new CardReadingArtFixture(Arg("--art-cache")));
                test.Automation = new ActionFeedbackSmoke(test.TestPort, scenario);
                test.Run(); return 0;
            }
            if (args.Contains("--smoke-ui-interactions")) {
                var scenario = new InteractionScenarioEngine();
                using var test = new TableWindow(TestTableServices.For(scenario), profile, null, null, size: size, initialState: scenario.State);
                test.Automation = new SmokeAutomation(test.TestPort, true);
                test.Run(); return 0;
            }
            if (args.Contains("--smoke-table-feel")) {
                var scenario = new InteractionScenarioEngine(); scenario.Present(PresentationSmoke.Example());
                using var test = new TableWindow(TestTableServices.For(scenario), profile, null, null, size: size, initialState: scenario.State);
                test.Automation = new TableFeelSmoke(test.TestPort, scenario);
                test.Run(); return 0;
            }
            if (args.Contains("--smoke-card-reading") || args.Contains("--smoke-card-states") || args.Contains("--smoke-compact-selection")) {
                if (args.Contains("--smoke-card-states")) new PlayPreferences { TextScale = 1.3f, Sounds = false, Automatic = false }.Save(profile);
                var scenario = new InteractionScenarioEngine(); scenario.Present(PresentationSmoke.Example());
                using var test = new TableWindow(TestTableServices.For(scenario) with { HistoryArchive = new HistorySmokeArchive() }, profile, null, null, size: size, initialState: scenario.State, artSource: new CardReadingArtFixture(Arg("--art-cache")));
                if (args.Contains("--test-offscreen")) {
                    test.Window.Position = new Microsoft.Xna.Framework.Point(-32000, -32000);
                    if (Control.FromHandle(test.Window.Handle) is Form captureWindow) {
                        captureWindow.Enabled = false;
                        captureWindow.ShowInTaskbar = false;
                        captureWindow.Shown += (_, _) => captureWindow.Hide();
                    }
                }
                test.Automation = new CardReadingSmoke(test.TestPort, scenario, selectionOnly: args.Contains("--smoke-compact-selection"), statesOnly: args.Contains("--smoke-card-states"));
                test.Run(); return 0;
            }
            if (args.Contains("--attachment-owned-checks")) {
                string ownedDirectory = Arg("--attachment-owned-checks") ?? throw new ArgumentException("Attachment checks require the provider envelope directory.");
                if (string.IsNullOrWhiteSpace(Arg("--profile"))) throw new ArgumentException("Attachment checks require an explicit --profile output directory.");
                AttachmentOwnedChecks.RunAsync(ownedDirectory, profile).GetAwaiter().GetResult(); return 0;
            }
            if (Arg("--replay-ai-decision") is { } decisionReplay) {
                AiDecisionReplayCommand.RunAsync(decisionReplay, profile).GetAwaiter().GetResult(); return 0;
            }
            if (Arg("--replay-projection") is { } projectionReplay) {
                ProjectionReplaySession.RunFile(projectionReplay, profile); return 0;
            }
            if (Arg("--check-polled-fanout-projection") is { } retainedFanout) {
                FanoutProjectionContinuityChecks.ReplayRetainedAsync(retainedFanout, profile).GetAwaiter().GetResult(); return 0;
            }
            var bundle = Arg("--engine-resources") ?? Path.Combine(AppContext.BaseDirectory, "engine");
            if (!Directory.Exists(bundle)) throw new IOException("Missing bundled engine. Run the native packaging script first, or pass --engine-resources pointing to the package's resources directory.");
            var backend = Arg("--engine") ?? "forge";
            if (backend != "forge") throw new NotSupportedException($"Engine '{backend}' is not installed. Available: forge.");
            var paths = new ForgePaths(Path.Combine(bundle, "runtime", "bin", "java.exe"), Arg("--engine-jar") ?? Path.Combine(bundle, "forge-engine.jar"), Path.Combine(bundle, "forge-res"), profile);
            if (args.Contains("--profile-game-time")) { GameTimeProfile.RunAsync(paths, args.Contains("--game-time-unpaced")).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--audit-gitrog-deck")) {
                AiReleaseGoldens.RunGitrogStandaloneAsync(paths, Arg("--production-engine-jar")
                    ?? throw new ArgumentException("Gitrog audit requires its actual production engine dependency."),
                    Arg("--deck-file")).GetAwaiter().GetResult(); return 0;
            }
            if (args.Contains("--ai-library-acquisition-journey")) {
                AiLibraryAcquisitionJourney.RunStandaloneAsync(paths, Arg("--fixture-mode") ?? "bundle",
                    Arg("--production-engine-jar"), Arg("--source-revision"), Arg("--source-manifest")).GetAwaiter().GetResult(); return 0;
            }
            if (args.Contains("--ai-punisher-choice-journey")) {
                AiPunisherChoiceJourney.RunStandaloneAsync(paths, Arg("--production-engine-jar"),
                    Arg("--source-revision"), Arg("--source-manifest")).GetAwaiter().GetResult(); return 0;
            }
            if (args.Contains("--smoke-cooperative-encounter")) {
                CooperativeEncounterEngineJourney.RunStandaloneAsync(paths).GetAwaiter().GetResult(); return 0;
            }
            if (args.Contains("--smoke-configured-simulation")) {
                ConfiguredSimulationEngineJourney.RunStandaloneAsync(paths).GetAwaiter().GetResult(); return 0;
            }
            if (args.Contains("--smoke-ai-team-goldens")) {
                AiReleaseGoldens.RunCooperativeStandaloneAsync(paths, Arg("--production-engine-jar")
                    ?? throw new ArgumentException("Team goldens require the actual production engine dependency.")).GetAwaiter().GetResult(); return 0;
            }
            if (args.Contains("--ai-typed-return-golden")) {
                AiReleaseGoldens.RunTypedReturnStandaloneAsync(paths, Arg("--production-engine-jar")
                    ?? throw new ArgumentException("Typed return golden requires the production engine dependency."),
                    Arg("--source-revision") ?? throw new ArgumentException("Typed return golden requires its source revision."),
                    Arg("--source-manifest") ?? throw new ArgumentException("Typed return golden requires its source manifest."))
                    .GetAwaiter().GetResult(); return 0;
            }
            if (args.Contains("--smoke-ai-resources")) {
                AiResourceQualificationJourney.RunStandaloneAsync(paths, Arg("--production-engine-jar")
                    ?? throw new ArgumentException("Resource qualification requires the actual production engine dependency.")).GetAwaiter().GetResult(); return 0;
            }
            if (args.Contains("--smoke-execution-journey")) {
                ExecutionEngineJourney.RunStandaloneAsync(paths, Arg("--production-engine-jar")
                    ?? throw new ArgumentException("The execution journey requires its real production engine dependency.")).GetAwaiter().GetResult();
                return 0;
            }
            if (args.Contains("--smoke-ai-repeated-cadence")) {
                AiRepeatedCadenceEngineJourney.RunStandaloneAsync(paths, Arg("--production-engine-jar")
                    ?? throw new ArgumentException("The cadence journey requires its real production engine dependency."), args.Contains("--tribute-batch")).GetAwaiter().GetResult();
                return 0;
            }
            if (args.Contains("--smoke-priority-responses")) {
                PriorityResponsesEngineJourney.RunStandaloneAsync(paths, Arg("--production-engine-jar")
                    ?? throw new ArgumentException("Priority response preparation requires its real production engine dependency.")).GetAwaiter().GetResult();
                return 0;
            }
            if (args.Contains("--smoke-deck-import")) { DeckImportSmoke.Run(paths, Arg("--import-file") ?? Path.Combine(AppContext.BaseDirectory, "Fixtures", "annotated-toph.txt"), size); return 0; }
            if (args.Contains("--smoke-engine-startup")) { EngineStartupRegression.RunAsync(paths).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-headless-engine")) { HeadlessEngineSmoke.RunAsync(paths, Arg("--production-engine-jar"), Arg("--source-revision"), Arg("--source-manifest")).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-whole-seat-ai")) { AiWholeSeatEngineCheck.RunStandaloneAsync(paths, args.Contains("--ai-complete")).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--reproduce-solo-freeze")) { SoloFreezeJourney.RunAsync(paths,
                long.Parse(Arg("--freeze-seed") ?? "261125"), args.Contains("--freeze-fast")).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-progress-recovery")) { ProgressRecoveryEngineJourney.RunAsync(paths).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-ai-campaign")) { AiEngineCampaign.RunStandaloneAsync(paths,
                AiCampaignLimits.ForProfile(Arg("--campaign-profile")), Arg("--production-engine-jar")).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--qualify-mixed-game")) { MixedGameCampaign.RunAsync(paths,
                Arg("--campaign-profile") ?? "release", Arg("--mixed-game-mode") switch {
                    null or "manual-stepped" => MixedGameDriveMode.ManualStepped,
                    "polled-background" => MixedGameDriveMode.PolledBackground,
                    var mode => throw new ArgumentException("Unknown mixed-game mode: " + mode)
                }).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--evaluate-ai-release")) { AiReleaseEvaluation.RunAsync(paths,
                Arg("--production-engine-jar") ?? throw new ArgumentException("Release evaluation requires --production-engine-jar for exact production provenance."),
                Arg("--source-revision") ?? throw new ArgumentException("Release evaluation requires --source-revision for the exact tested source."),
                Arg("--source-manifest")).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke")) { NativeSmoke.RunAsync(paths).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-polled-mixed")) { PolledMixedLobbyEngineJourney.RunStandaloneAsync(paths).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-polled-mana-output")) { PolledManaOutputEngineJourney.RunStandaloneAsync(paths,
                Arg("--production-engine-jar") ?? throw new ArgumentException("The payment fixture requires its actual production engine dependency."),
                Arg("--source-revision"), Arg("--source-manifest")).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-polled-fanout")) { PolledFanoutEngineJourney.RunStandaloneAsync(paths,
                Arg("--production-engine-jar") ?? throw new ArgumentException("The polled fanout fixture requires its actual production engine dependency."),
                Arg("--source-revision"), Arg("--source-manifest")).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-ai")) { AiSmoke.RunAsync(paths).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-cleanup")) { CleanupSmoke.RunAsync(paths).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-analysis-adapter")) { AnalysisRegression.RunAsync(paths).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-workshop-adapter")) { DeckWorkshopRegression.RunAsync(paths).GetAwaiter().GetResult(); return 0; }
            if (args.Contains("--smoke-lobby-ai-seats")) { LobbyAiSeatSmoke.Run(paths, size); return 0; }
            if (args.Contains("--smoke-lobby-three-player")) { LobbyThreePlayerSmoke.Run(paths, size); return 0; }
            var engine = new ForgeEngine(paths);
            if (args.Contains("--smoke-deck-experience"))
                (PlayPreferences.Load(profile) with { TextScale = 1.3f, Automatic = false, Sounds = false }).Save(profile);
            try {
                using var game = new TableWindow(TestTableServices.For(engine), profile, Arg("--capture"), Arg("--fixture"), size);
                using var lobbySmoke = args.Contains("--smoke-lobby") ? new LobbySmoke(game.TestPort, paths) : null;
                if (lobbySmoke != null) game.Automation = lobbySmoke;
                if (args.Contains("--smoke-ui-ai")) game.Automation = new SmokeAutomation(game.TestPort, false);
                if (args.Contains("--smoke-deck-building")) game.Automation = new DeckBuildingSmoke(game.TestPort);
                if (args.Contains("--smoke-analysis")) game.Automation = new AnalysisSmoke(game.TestPort);
                if (args.Contains("--smoke-workshop")) game.Automation = new DeckWorkshopSmoke(game.TestPort);
                if (args.Contains("--smoke-printings")) game.Automation = new PrintingsSmoke(game.TestPort);
                if (args.Contains("--smoke-deck-tuning")) game.Automation = new DeckTuningSmoke(game.TestPort);
                if (args.Contains("--smoke-deck-experience")) game.Automation = new DeckExperienceSmoke(game.TestPort);
                if (args.Contains("--capture-deck-workspace")) game.Automation = new DeckWorkspaceCapture(game.TestPort);
                game.Run();
            } finally { engine.DisposeAsync().AsTask().GetAwaiter().GetResult(); }
            return 0;
        } catch (Exception ex) {
            Console.Error.WriteLine(ex);
            File.WriteAllText(Path.Combine(profile, "native-error.log"), ex.ToString());
            if (!testRun && !args.Contains("--capture")) MessageBox.Show(ex.Message, "Mana Table", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
