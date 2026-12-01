using System.Collections.Immutable;
using System.Diagnostics;
using System.Text.Json;
using Mana.Contracts;
using Mana.Client;
using Mana.Renderer;
using Mana.Table.Interaction;
using Mana.Table.Presentation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;
using Point = Microsoft.Xna.Framework.Point;
using Keys = Microsoft.Xna.Framework.Input.Keys;

namespace Mana.Table;

// Exercises the production application, composition and input paths. The
// controlled connection validates scoped commands; it does not simulate rules.
internal static partial class HeadlessPresentationSmoke
{
    internal static void Run(string profile, string? group = null)
    {
        Directory.CreateDirectory(profile);
        var checks = new List<string>();
        var trace = new List<object>();
        var performance = new List<object>();
        string? error = null;
        void Check(bool passed, string description)
        {
            if (!passed) throw new InvalidOperationException(description);
            checks.Add(description);
        }
        try {
            if (group != null) {
                if (group == "startup-playback") StartupPlaybackChecks.Run(profile, Check);
                else if (group == "milling") { MillPresentationChecks.Run(Check); MillPresentationChecks.RunPresentation(profile, Check); }
                else if (group == "attachment-capabilities") AttachmentCapabilityWireChecks.Run(Check);
                else if (group == "attachment-owned") AttachmentOwnedChecks.RunPinned(profile, Check);
                else if (group == "ai-experiments") {
                    AiFixtureIsolationChecks.Run(profile, Check);
                    LibraryAcquisitionWireChecks.Run(Check);
                    RememberedMillLifeLossWireChecks.Run(Check);
                    AiExperimentWorkerChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                    AiExperimentReplayChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                    AiLibraryAcquisitionOwnedChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                    AiLibraryAcquisitionJourney.RunAuditChecks(Check);
                    AiExperimentNaturalChecks.Run(profile, Check);
                }
                else if (group == "engine-diagnostics") ForgeDiagnosticsProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                else if (group == "pending-operations") { PendingOperationsWireChecks.Run(Check); StackAnalysisProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult(); }
                else if (group == "updates-owner") UpdateOwnershipChecks.Run(profile, Check);
                else if (group == "history-owner") {
                    HistoryPresentationSessionChecks.Run(profile, Check);
                    HistoryAnnouncementPresentationChecks.Run(profile, Check);
                }
                else if (group == "ai-pods") PregameFlowChecks.RunAiPods(profile, Check);
                else if (group == "capture-png") CapturePngChecks.Run(Check);
                else if (group == "mana-pool") CheckManaPoolPaymentClarity(profile, Check, trace, performance);
                else if (group == "mana-maximum") { ManaFundingWireChecks.Run(Check); ManaMaximumPresentationChecks.Run(profile, Check); }
                else if (group == "keyword-help") CheckKeywordHelp(profile, Check, trace, performance);
                else if (group == "commander-combat") CommanderCombatWireChecks.Run(Check);
                else if (group == "departed-defender") CheckDepartedDefender(profile, Check, trace, performance);
                else if (group == "priority-notifications") PriorityNotificationChecks.Run(profile, Check);
                else if (group == "priority-abilities") CheckPriorityAbilityPreferences(profile, Check, trace, performance);
                else if (group == "numeric-amounts") TypedAmountChecks.Run(profile, Check);
                else if (group == "target-restrictions") {
                    TargetRestrictionWireChecks.Run(Check);
                    TargetRestrictionPresentationChecks.Run(profile, Check);
                }
                else if (group == "trigger-batch") TriggerBatchPresentationChecks.Run(profile, Check);
                else if (group == "match-header") MatchHeaderInteractionChecks.Run(profile, Check);
                else if (group == "cooperative-lobby") CooperativeLobbyInteractionChecks.Run(profile, Check);
                else if (group == "cooperative-opening") CooperativeOpeningChecks.Run(Check);
                else if (group == "public-projection") ForgePublicProjectionChecks.Run(profile, Check);
                else if (group == "known-action-faces") CheckKnownActionFaces(profile, Check, trace, performance);
                else if (group == "polled-receipt-processing") {
                    PolledReceiptProcessingChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                    PolledInputReceiptChecks.RunAsync(Check).GetAwaiter().GetResult();
                }
                else if (group == "owner-read-admission") PolledFullGameContractChecks.RunOwnerReadAdmissionControlsAsync(profile, Check).GetAwaiter().GetResult();
                else if (group == "owner-command-wake") PolledFullGameContractChecks.RunCommandCompletionWakeAsync(profile, Check).GetAwaiter().GetResult();
                else if (group == "polled-evidence") PolledEvidenceInboxChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                else if (group == "ai-campaign-wait") {
                    AiCampaignStepWaitChecks.RunAsync(Check).GetAwaiter().GetResult();
                    AiCampaignStepWaitNegativeChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                }
                else if (group == "typed-return-evidence") AiReleaseGoldens.CheckTypedReturnEvidence(Check);
                else if (group == "cooperative-stack") AiReleaseGoldens.CheckCooperativeStackWitness(Check);
                else if (group == "owner-read-marker") PolledFullGameContractChecks.RunOwnerReadMarkerControlAsync(profile, Check).GetAwaiter().GetResult();
                else if (group == "owner-read-related") PolledFullGameContractChecks.RunOwnerReadRelatedAsync(profile, Check).GetAwaiter().GetResult();
                else if (group == "owner-read-lineage") PolledFullGameContractChecks.RunOwnerReadLineageControlAsync(profile, Check).GetAwaiter().GetResult();
                else if (group == "owner-read-manual-source") PolledFullGameContractChecks.RunManualSourceLineageControlAsync(profile, Check).GetAwaiter().GetResult();
                else if (group == "configured-simulation") {
                    PolledReceiptProcessingChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                    PolledFullGameContractChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                    SmokeSourceReadChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                    JourneyProgressClockChecks.Run(Check);
                    ConfiguredSimulationWireChecks.Run(Check);
                    AiCampaignQualificationChecks.Run(Check);
                    MixedGameQualificationChecks.Run(Check);
                    ResourceEvidenceWireChecks.Run(Check);
                    ConfiguredSimulationProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                    AutomatedHistoryProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                    HistoryAnnouncementPresentationChecks.Run(profile, Check);
                    ForgeRequestCancellationProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                    ForgeDiagnosticsProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                    OwnedDecisionObservationProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                }
                else if (group == "encounter-start") {
                    EncounterStartWireChecks.Run(Check);
                    EncounterStartProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                }
                else if (group == "play-access") CheckPlayAccess(profile, Check, trace, performance);
                else if (group == "play-affordability") CheckPlayAffordability(profile, Check, trace, performance);
                else if (group == "quick-mana") CheckQuickMana(profile, Check, trace, performance);
                else if (group == "table-presence") {
                    CheckTablePresence(profile, Check);
                    TablePresenceWireChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                    PolledMixedLobbyEngineJourney.CheckPresencePreparation(Check);
                    PolledPresenceSequenceChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                }
                else if (group == "table-choices") CheckTableChoices(profile, Check);
                else if (group == "attachment-stack") AttachmentStackChecks.Run(profile, Check);
                else if (group == "visible-auto") {
                    VisibleAutoPriorityChecks.Run(profile, Check);
                    QuietPriorityPresentationChecks.Run(profile, Check);
                    PriorityContinuationChecks.Run(profile, Check);
                }
                else if (group == "priority-responses") PriorityResponsesProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                else if (group == "server-auto") {
                    PriorityResponsesProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                    AutomatedPriorityProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
                    Utf8JsonLinesChecks.Run(Check);
                    PriorityContinuationWireChecks.Run(Check);
                    ServerAutoPresentationChecks.Run(profile, Check);
                    VisibleAutoPriorityChecks.Run(profile, Check);
                    QuietPriorityPresentationChecks.Run(profile, Check);
                    PriorityContinuationChecks.Run(profile, Check);
                    PolledFullGameContractChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
                }
                else if (group == "pending-effects") {
                    FiniteResolutionPresentationChecks.RunFreshClick(profile, Check);
                    PendingEffectPresentationChecks.Run(profile, Check);
                    StackCombatLayoutChecks.Run(profile, Check);
                }
                else if (group == "background-input") BackgroundInputChecks.Run(profile, Check);
                else if (group == "seated-plane") {
                    TableSurfaceProjectionChecks.Run(Check);
                    SeatZoneChecks.Run(profile, Check);
                    SharedTableStudyChecks.Run(Check);
                    AttachmentStackChecks.Run(profile, Check);
                    BoardViewChecks.Run(Check);
                    CardPlayChecks.Run(Check);
                    CardPlayChecks.RunPresentation(profile, Check);
                }
                else throw new ArgumentException("Unknown headless presentation group: " + group);
                return;
            }
            PresentationRunChecks.Run(profile, Check);
            Utf8JsonLinesChecks.Run(Check);
            StartupPlaybackChecks.Run(profile, Check);
            CheckFinishedTable(profile, Check, trace, performance);
            ProviderIsolationChecks.Run(Check);
            ManaFundingWireChecks.Run(Check);
            ManaMaximumPresentationChecks.Run(profile, Check);
            AutomatedWireFailureChecks.Run(profile, Check);
            PriorityResponsesProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
            AutomatedPriorityProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
            CostOrderingWireChecks.Run(Check);
            ExecutionWireChecks.Run(Check);
            CommanderCombatWireChecks.Run(Check);
            TargetRestrictionWireChecks.Run(Check);
            MatchOutcomeWireChecks.Run(Check);
            MatchSetupWireChecks.Run(Check);
            ConfiguredSimulationWireChecks.Run(Check);
            PolledReceiptProcessingChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
            PolledFullGameContractChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
            SmokeSourceReadChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
            JourneyProgressClockChecks.Run(Check);
            AiCampaignQualificationChecks.Run(Check);
            AiCampaignStepWaitChecks.RunAsync(Check).GetAwaiter().GetResult();
            AiCampaignStepWaitNegativeChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
            MixedGameQualificationChecks.Run(Check);
            ResourceEvidenceWireChecks.Run(Check);
            ConfiguredSimulationProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
            AutomatedHistoryProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
            ForgeRequestCancellationProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
            ForgeDiagnosticsProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
            OwnedDecisionObservationProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
            EncounterStartWireChecks.Run(Check);
            EncounterStartProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
            CooperativeOpeningChecks.Run(Check);
            HistoryWireChecks.Run(Check);
            HistoryAnnouncementPresentationChecks.Run(profile, Check);
            GameplayUndoWireChecks.Run(Check);
            FiniteResolutionWireChecks.Run(Check);
            FiniteStackYieldWireChecks.Run(Check);
            PriorityContinuationWireChecks.Run(Check);
            ServerAutoPresentationChecks.Run(profile, Check);
            ProjectionRecordingChecks.Run(profile, Check);
            PendingOperationsWireChecks.Run(Check);
            StackAnalysisProtocolProbe.RunAsync(profile, Check).GetAwaiter().GetResult();
            AttachmentCapabilityWireChecks.Run(Check);
            AttachmentOwnedChecks.RunPinned(profile, Check);
            AiFixtureIsolationChecks.Run(profile, Check);
            LibraryAcquisitionWireChecks.Run(Check);
            RememberedMillLifeLossWireChecks.Run(Check);
            AiExperimentWorkerChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
            AiExperimentReplayChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
            AiLibraryAcquisitionOwnedChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
            AiLibraryAcquisitionJourney.RunAuditChecks(Check);
            AiExperimentNaturalChecks.Run(profile, Check);
            BlockingCapacityWireChecks.Run(Check);
            BlockRepairWireChecks.Run(Check);
            ManaColorPaymentWireChecks.Run(Check);
            ManaReductionWireChecks.Run(Check);
            HandReductionWireChecks.Run(Check);
            AiReleaseGoldens.CheckReceiptEvidence(Check);
            AiReleaseGoldens.CheckTypedReturnEvidence(Check);
            AiReleaseGoldens.CheckCooperativeStackWitness(Check);
            AiEngineCampaign.CheckDisclosureBounds(Check);
            ForgePublicProjectionChecks.Run(profile, Check);
            CapturePngChecks.Run(Check);
            UpdateOwnershipChecks.Run(profile, Check);
            CheckKnownActionFaces(profile, Check, trace, performance);
            PregameFlowChecks.Run(profile, Check);
            CooperativeLobbyInteractionChecks.Run(profile, Check);
            DeckLibraryPresentationChecks.Run(profile, Check);
            DecisionDockInteractionChecks.Run(profile, Check);
            SemanticCommandPresentationChecks.Run(profile, Check);
            CheckOptionalDecisions(profile, Check, trace, performance);
            CheckCounterCost(profile, Check, trace, performance);
            CheckRulesReader(profile, Check, trace, performance);
            CheckKeywordHelp(profile, Check, trace, performance);
            CheckHandSourceAlternatives(profile, Check, trace, performance);
            CheckPlayAffordability(profile, Check, trace, performance);
            CheckQuickMana(profile, Check, trace, performance);
            CheckTablePresence(profile, Check);
            MillPresentationChecks.RunPresentation(profile, Check);
            CheckTableChoices(profile, Check);
            TablePresenceWireChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
            PolledMixedLobbyEngineJourney.CheckPresencePreparation(Check);
            PolledPresenceSequenceChecks.RunAsync(profile, Check).GetAwaiter().GetResult();
            CheckMatchFailure(profile, Check, trace, performance);
            ConcessionLifetimeChecks.Run(profile, Check);
            GameplayUndoPresentationChecks.Run(profile, Check);
            CheckDepartedDefender(profile, Check, trace, performance);
            CheckStackArrival(profile, Check, trace, performance);
            DrawTriggersSmoke.RunHeadless(profile, Check);
            TriggerBatchPresentationChecks.Run(profile, Check);
            FiniteResolutionPresentationChecks.Run(profile, Check);
            OptionalPaymentPresentationChecks.Run(profile, Check);
            CombatGroupPresentationChecks.Run(profile, Check);
            CheckTurnPass(profile, Check, trace, performance);
            CheckChoiceEligibility(profile, Check, trace, performance);
            CheckPlayAccess(profile, Check, trace, performance);
            ManaPaymentSmoke.RunHeadless(profile, Check);
            CheckManaPoolPaymentClarity(profile, Check, trace, performance);
            CommanderInteractionChecks.Run(profile, Check);
            DisclosedSourceInteractionChecks.Run(profile, Check);
            LinkedSourceInteractionChecks.Run(profile, Check);
            QuietPriorityPresentationChecks.Run(profile, Check);
            VisibleAutoPriorityChecks.Run(profile, Check);
            PriorityContinuationChecks.Run(profile, Check);
            CheckPriorityAbilityPreferences(profile, Check, trace, performance);
            MatchHeaderInteractionChecks.Run(profile, Check);
            TableSurfaceProjectionChecks.Run(Check);
            SeatZoneChecks.Run(profile, Check);
            KeyboardCameraChecks.Run(profile, Check);
            BackgroundInputChecks.Run(profile, Check);
            PriorityNotificationChecks.Run(profile, Check);
            AudioSettingsChecks.Run(profile, Check);
            TokenArtworkChecks.Run(profile, Check);
            AttachmentStackChecks.Run(profile, Check);
            PendingEffectPresentationChecks.Run(profile, Check);
            TargetRestrictionPresentationChecks.Run(profile, Check);
            TypedAmountChecks.Run(profile, Check);
            StackCombatLayoutChecks.Run(profile, Check);
            CardPlayChecks.RunPresentation(profile, Check);
            ImpactFeedbackChecks.RunPresentation(profile, Check);
            PublicActivityCursorChecks.RunPresentation(profile, Check);
            foreach (bool directChoices in new[] { false, true }) {
                var handState = Example();
                var hand = handState.Viewer!.Zone("Hand").Cards;
                handState = handState with { Turn = 0, Combat = null, Decision = new Decision("", new DecisionContext(Message: "Choose a card from your hand."), (directChoices) ? new OptionsPayload(new ChoiceSelection(directChoices ? hand.Select((card, index) => new Choice(17 + index, card.Name, card) { CardId = card.VisualId }).ToImmutableArray() : [], new SelectionRange(1, 1), [])) : new EntitySelectionPayload(new DecisionReply("Confirm", false), new DecisionReply("Cancel", false), [], new SelectionRange(1, 1))) };
                using var run = new Runner(profile, directChoices ? "hand-choice-inspection" : "hand-input-inspection", handState, trace, performance);
                run.Tick("hand-selection");
                string initialPrompt = run.View.Match!.Decision!.Id;
                run.ClickCard("hand-a"); run.Settle("inspect-before-choosing");
                Check(run.Frame.Cards.Single(card => card.Id == "hand-a").Focused
                        && run.View.Match?.Decision?.Id == initialPrompt && !run.View.Busy
                        && run.View.Selections.Count == 0 && run.Engine.Replies.Count == 0
                        && Text(run.Frame).Contains("Choose card") && run.Frame.Hits.Any(hit => hit.Id == "read-card-action"),
                    "A required hand selection first opens its full card and separate choice action without selecting, discarding or answering the prompt");
                run.ClickCard("hand-b", originalHandSlot: true); run.Settle("inspect-another-candidate");
                Check(run.Frame.Cards.Single(card => card.Id == "hand-b").Focused
                        && !run.Frame.Cards.Single(card => card.Id == "hand-a").Focused
                        && run.View.Selections.Count == 0 && run.Engine.Replies.Count == 0,
                    "Browsing another hand candidate changes only the reader, including a one-card required choice");
                var oldAction = run.Hit("read-card-action");
                var oldPoint = run.PointFor(oldAction);
                run.Input(oldPoint, left: ButtonState.Pressed, label: "press-old-hand-choice");
                run.Present(run.Engine.State);
                run.Input(oldPoint, label: "release-after-prompt-replacement");
                Check(run.Engine.Replies.Count == 0 && run.View.Selections.Count == 0 && !run.View.CurrentHit(oldAction),
                    "Replacing the required prompt between press and release rejects its captured hand-choice action");
                run.Settle("current-hand-choice");
                var currentCard = run.View.Match!.Viewer!.Zone("Hand").Cards.Single(card => card.VisualId == "hand-b");
                string prompt = run.View.Match.Decision!.Id;
                run.ClickHit("read-card-action");
                if (directChoices) {
                    Check(run.View.Selections.SequenceEqual([18]) && run.Engine.Replies.Count == 0,
                        "The explicit hand choice stages its original offered index without confirming the card list");
                    run.ClickCard("hand-b"); run.Settle("read-selected-candidate");
                    Check(Text(run.Frame).Contains("Deselect") && run.View.Selections.SequenceEqual([18]),
                        "Inspecting a chosen hand card retains its selection and exposes the separate Deselect action");
                    run.ClickHit("read-card-action");
                    Check(run.View.Selections.Count == 0 && run.Engine.Replies.Count == 0,
                        "Deselect reverses the local hand choice without sending a game command");
                    run.ClickCard("hand-b"); run.Settle("choose-again"); run.ClickHit("read-card-action"); run.ClickHit("confirm");
                    run.Until(() => !run.View.Busy && run.Engine.Replies.Count == 1, "confirm-hand-choice");
                    Check(run.Engine.Replies.Single() is ChooseOptions choice && choice.DecisionId == prompt && choice.Choices.SequenceEqual([18]),
                        "Only explicit final confirmation submits the exact current hand-choice index");
                } else {
                    run.Until(() => !run.View.Busy && run.Engine.Replies.Count == 1, "choose-hand-input");
                    Check(run.Engine.Replies.Single() is SelectCard selected && selected.DecisionId == prompt && selected.Card == currentCard.Key,
                        "Only the explicit reader choice submits one current engine card-selection command");
                }
            }
            using (var run = new Runner(profile, "reading-and-scope", Example(), trace, performance)) {
                var first = run.Tick("initial");
                var second = run.ReadFrame("same-time");
                Check(Fingerprint(first.Drawing).SequenceEqual(Fingerprint(second.Drawing))
                    && first.Cards.Select(card => (card.Id, card.Display)).SequenceEqual(second.Cards.Select(card => (card.Id, card.Display))),
                    "The actual application composes identical typed drawing and card geometry for unchanged state and time");
                Check(first.Drawing.Commands.Count > 0 && first.Hits.Count > 0 && first.Scene != null
                    && first.Drawing.Commands.OfType<DrawCommand.Surface>().All(command => command.Texture == null),
                    "Production table composition creates drawing, scene and input data without a graphics device or card textures");

                run.ClickCard("hand-a"); run.Settle("reader-a");
                var readerA = run.Frame.Cards.Single(card => card.Id == "hand-a");
                var readerAction = run.Hit("read-card-action");
                var actionBounds = readerAction.Bounds;
                Check(readerA.Focused && readerA.Display.Size.X == 410
                    && run.View.HitAt(actionBounds.Center) is { } actionHit && actionHit.Id == readerAction.Id && actionHit.Scope == readerAction.Scope
                    && run.View.CardPaintCount("hand-a") == 1
                    && run.Engine.Replies.Count == 0,
                    "Legacy engine card clicks paint the lifted face once and retain an exposed current action hit without submitting a game action while reading");
                var pinnedA = run.Frame;
                var readerStart = pinnedA.Cards.Single(card => card.Id == "hand-a").Display.Center.ToPoint();
                var readerDrag = readerStart + new Point(20, 0);
                run.Input(readerStart, left: ButtonState.Pressed, label: "press-expanded-hand-face");
                run.Input(readerDrag, left: ButtonState.Pressed, label: "small-drag-inside-reader-origin");
                run.Input(readerDrag, label: "release-inside-reader-origin");
                run.Settle("uncommitted-reader-drag");
                Check(run.Engine.Replies.Count == 0 && !run.View.Busy
                    && run.View.Match!.Viewer!.Zone("Hand").Cards.Any(card => card.VisualId == "hand-a"),
                    "Twenty pixels of movement on an expanded hand card is insufficient deliberate displacement to submit a play");
                run.ClickCard("hand-a"); run.Settle("reader-a-restored");
                run.ClickCard("hand-b", originalHandSlot: true); run.Settle("reader-b");
                Check(run.Frame.Cards.Single(card => card.Id == "hand-b").Focused
                    && !run.Frame.Cards.Single(card => card.Id == "hand-a").Focused
                    && run.View.CardPaintCount("hand-a") == 1 && run.View.CardPaintCount("hand-b") == 1 && run.Engine.Replies.Count == 0,
                    "A pinned card leaves the adjacent original hand slot available to real pointer input");
                run.ClickCard("hand-b"); run.Settle("reader-b-closed");
                Check(!run.Frame.Cards.Any(card => card.Focused)
                    && run.Frame.Cards.Single(card => card.Id == "hand-b").Display.Size.X == 137,
                    "A second click restores the selected hand card's compact production geometry");

                run.ClickCard("hand-a"); run.Settle("reader-before-play");
                string decision = run.View.Match!.Decision!.Id;
                string key = run.View.Match.Viewer!.Zone("Hand").Cards.Single(card => card.VisualId == "hand-a").Key;
                var playAction = run.Hit("read-card-action");
                run.Input(new(20, 60), label: "reader-action-idle");
                var idleFill = run.Frame.Drawing.Commands.OfType<DrawCommand.Panel>().Single(panel => panel.Bounds == playAction.Bounds).FillColor;
                run.Input(playAction.Bounds.Center, label: "reader-action-hover");
                var hoverFill = run.Frame.Drawing.Commands.OfType<DrawCommand.Panel>().Single(panel => panel.Bounds == playAction.Bounds).FillColor;
                run.Input(playAction.Bounds.Center, left: ButtonState.Pressed, label: "reader-action-pressed");
                var pressedFill = run.Frame.Drawing.Commands.OfType<DrawCommand.Panel>().Single(panel => panel.Bounds == playAction.Bounds).FillColor;
                Check(idleFill != hoverFill && hoverFill != pressedFill && run.Engine.Replies.Count == 0,
                    "The on-card action distinguishes pointer hover and press through production drawing without submitting before release");
                run.Input(playAction.Bounds.Center, label: "reader-action-release");
                run.Until(() => !run.View.Busy && run.Engine.Replies.Count == 1, "play-confirmed");
                var reply = run.Engine.Replies.Single();
                Check(reply is PlayCard played && played.DecisionId == decision && played.Card == key
                    && run.View.Match!.Viewer!.Zone("Battlefield").Cards.Any(card => card.VisualId == "hand-a"),
                    "The explicit reader action sends exactly the current scoped card command through ClientSession");
                Check(pinnedA.Cards.Single(card => card.Id == "hand-a").Focused
                    && pinnedA.Cards.Single(card => card.Id == "hand-a").Display.Size.X == 410,
                    "Later input and preparedUpdates cannot change a previously published card frame");

                run.ClickCard("hand-b"); run.Settle("before-stale-press");
                var action = run.Hit("read-card-action"); var point = run.PointFor(action);
                run.Input(point, left: ButtonState.Pressed, label: "press-old-decision");
                run.Present(run.Engine.State with { Decision = run.Engine.State.Decision! with { Context = run.Engine.State.Decision!.Context with { Message = "A refreshed priority window." } } });
                run.Input(point, label: "release-after-decision-change");
                Check(run.Engine.Replies.Count == 1 && !run.View.Busy,
                    "Changing the authoritative decision between press and release rejects the obsolete input scope");
                Check(Fingerprint(first.Drawing).SequenceEqual(Fingerprint(second.Drawing)) && first.Hits.Count == second.Hits.Count,
                    "Old drawing commands and interaction snapshots remain detached from subsequent frames");
            }

            using (var run = new Runner(profile, "reader-drag-to-play", Example(), trace, performance)) {
                run.Tick("initial");
                string decision = run.View.Match!.Decision!.Id;
                string key = run.View.Match.Viewer!.Zone("Hand").Cards.Single(card => card.VisualId == "hand-a").Key;
                var drag = run.DragReaderCard("hand-a");
                var held = run.View.DisplayedPose("hand-a");
                Check(drag.Reader.Contains(drag.Drop) && !drag.Anchor.Contains(drag.Drop) && TableWorld.CanPlayAt(drag.Drop)
                    && held is { } pose && pose.Size == new Vector2(132, 185)
                    && pose.Center == drag.Drop.ToVector2() + new Vector2(0, -72)
                    && !run.Frame.Cards.Any(card => card.Id == "hand-a" && card.Focused) && run.Engine.Replies.Count == 0,
                    "A deliberate reader-face drag becomes a compact held card above the pointer while remaining inside its former reader area");
                run.Input(drag.Drop, label: "release-reader-face-on-board");
                run.Until(() => !run.View.Busy && run.Engine.Replies.Count == 1, "reader-drag-play-confirmed");
                Check(run.Engine.Replies.Single() is PlayCard reply
                    && reply.DecisionId == decision && reply.Card == key
                    && run.View.Match!.Viewer!.Zone("Battlefield").Cards.Any(card => card.VisualId == "hand-a"),
                    "Releasing a deliberate reader-face drag on the board submits exactly the current scoped hand play without crossing the old reader boundary");
            }

            foreach (string condition in new[] { "escape", "escape-on-release", "right-click", "outside-board", "over-control", "hand-anchor", "new-prompt", "new-key", "permission-revoked", "visibility-revoked" }) {
                var state = Example();
                if (condition == "hand-anchor") state = state with { Players = state.Players.Select(player => player.Id != state.ViewerId ? player : player with {
                    Zones = player.Zones.Select(zone => zone.Name != "Hand" ? zone : zone with { Count = 1, Cards = zone.Cards.Take(1).ToImmutableArray() }).ToImmutableArray()
                }).ToImmutableArray() };
                using var run = new Runner(profile, "reader-drag-" + condition, state, trace, performance);
                run.Tick("initial");
                var drag = run.DragReaderCard("hand-a");
                var release = drag.Drop;
                KeyboardState? releaseKeys = null;
                if (condition == "escape") run.Input(release, left: ButtonState.Pressed, label: "cancel-held-card-with-escape", keys: new(Keys.Escape));
                else if (condition == "escape-on-release") releaseKeys = new(Keys.Escape);
                else if (condition == "right-click") run.Input(release, left: ButtonState.Pressed, right: ButtonState.Pressed, label: "cancel-held-card-with-right-click");
                else if (condition == "outside-board") release = new(20, 60);
                else if (condition == "over-control") {
                    var control = run.Hit("confirm");
                    release = control.Bounds.Center;
                    Check(TableWorld.CanPlayAt(release) && run.View.HitAt(release)?.Id == control.Id,
                        "The invalid control destination lies inside the generic play area and has actual UI hit precedence");
                } else if (condition == "hand-anchor") {
                    release = drag.Anchor.Point(.5f, .01f).ToPoint();
                    Check(drag.Anchor.Contains(release) && TableWorld.CanPlayAt(release),
                        "The one-card hand anchor overlaps the generic play area, so its actual pose must prevent a drop");
                } else if (condition == "new-prompt") run.Present(run.Engine.State with {
                    Decision = run.Engine.State.Decision! with { Context = run.Engine.State.Decision!.Context with { Message = "A replacement priority window." } }
                });
                else {
                    var current = run.View.Match!;
                    run.QueueExact(current with { Revision = current.Revision + 1, Players = current.Players.Select(player => player.Id != current.ViewerId ? player : player with {
                        Zones = player.Zones.Select(zone => zone.Name != "Hand" ? zone : zone with {
                            Count = zone.Count - (condition == "visibility-revoked" ? 1 : 0),
                            Cards = zone.Cards.Where(card => condition != "visibility-revoked" || card.VisualId != "hand-a")
                                .Select(card => card.VisualId != "hand-a" ? card : condition == "new-key"
                                    ? card with { Key = card.Key + ":replacement" } : card with { Selectable = false }).ToImmutableArray()
                        }).ToImmutableArray()
                    }).ToImmutableArray() });
                }
                run.Input(release, label: "release-after-" + condition, keys: releaseKeys);
                run.Settle("reader-drag-rejected-" + condition);
                Check(run.Engine.Replies.Count == 0 && !run.View.Busy
                    && (condition != "visibility-revoked" || !run.Frame.Cards.Any(card => card.Id == "hand-a")),
                    $"A reader-origin hand drag cannot submit a play after {condition} and cannot retain a revoked card face");
            }

            using (var run = new Runner(profile, "generic-state-and-privacy", Example(), trace, performance)) {
                run.Tick("day-and-current-mana");
                Check(Text(run.Frame).Contains("Day") && Text(run.Frame).Contains("Momentum 6/6 MAX")
                    && run.View.ManaPoolBadge(0) is { Total: 2 },
                    "Actual drawing commands show table Day, an unfamiliar player maximum of six, and the current colorless pool");
                run.View.OpenBattlefield(0); run.Tick("focused-battlefield");
                var focusCard = run.Frame.Hits.First(hit => hit.Id.StartsWith("battlefield-focus-card:", StringComparison.Ordinal));
                run.ClickHit(focusCard.Id); run.Settle("reader-over-focused-battlefield");
                bool hadReader = run.Frame.Cards.Any(card => card.Focused);
                run.Input(new(20, 60), label: "escape-reader-only", keys: new(Microsoft.Xna.Framework.Input.Keys.Escape));
                run.Tick("reader-dismissed-parent-retained");
                Check(hadReader && !run.Frame.Cards.Any(card => card.Focused) && run.View.ZoneName == "Battlefield"
                    && run.Frame.Hits.Any(hit => hit.Id == "battlefield-focus-close") && run.Engine.Replies.Count == 0,
                    "Escape dismisses the top card reader while preserving its focused battlefield workspace and unanswered decision");
                run.ClickHit("battlefield-focus-close"); run.Tick("back-to-table");
                run.ClickCard("public-ward", right: true);
                Check(run.View.Overlay == "inspect"
                    && Text(run.Frame).Any(text => text.Contains("Ward {2} ×2") && text.Contains("Protection from blue"))
                    && run.Engine.Replies.Count == 0,
                    "The production inspector renders qualified Ward and protection descriptors without dispatching an action");
                run.ClickHit("close-overlay");
                var beforeSourceChoice = run.Engine.State;
                var choiceSource = beforeSourceChoice.Viewer!.Zone("Battlefield").Cards.Single(card => card.VisualId == "public-ward");
                run.Present(beforeSourceChoice with { Decision = new Decision("", new DecisionContext(Source: new DecisionSource(CardId: choiceSource.VisualId, Card: choiceSource, ControllerId: 0, Zone: "Battlefield")), new AbilityChoicePayload(new ChoiceSelection([new(17, "First reported ability", null), new(42, "Second reported ability", null)], new SelectionRange(1, 1), []))) });
                run.Tick("text-choice-with-current-source");
                var sourceChoice = run.Engine.State;
                var sourcePrompt = sourceChoice.Decision!;
                Check(new[] { "choice:17", "choice:42" }.All(id => run.Frame.Hits.Any(hit => hit.Id == id))
                    && run.Frame.Cards.Any(card => card.Id == choiceSource.VisualId && card.Zone == "Battlefield")
                    && new[] { "hand-a", "hand-b" }.All(id => run.Frame.Cards.Any(card => card.Id == id && card.Zone == "Hand"))
                    && !run.Frame.Cards.Any(card => card.Zone == "Stack" && card.Card.VisualId == choiceSource.VisualId)
                    && !run.Frame.Hits.Any(hit => hit.Id == "stack")
                    && !run.Frame.Hits.Any(hit => hit.Id is "close-overlay" or "choicesfilter" or "choicesclear" or "choice-cancel" or "choicesdone")
                    && run.Engine.Replies.Count == 0,
                    "Required inline ability actions retain the actual battlefield and hand while exposing original indexes without a modal, confirmation or automatic reply");
                string sourceGame = run.View.Match!.Id, sourceDecision = run.View.Match.Decision!.Id;
                run.ClickCard(choiceSource.VisualId, right: true);
                Check(run.View.Overlay == "inspect" && run.View.Match!.Id == sourceGame
                    && run.View.Match.Decision!.Id == sourceDecision
                    && run.View.Selections.Count == 0 && run.Engine.Replies.Count == 0
                    && Text(run.Frame).Contains(choiceSource.Name)
                    && Text(run.Frame).Contains($"Power / toughness: {choiceSource.Power}/{choiceSource.Toughness}")
                    && Text(run.Frame).Any(text => text.Contains("Ward {2} ×2") && text.Contains("Protection from blue")),
                    "Clicking the ability source inspects its current public state while preserving the exact unanswered decision without selecting or activating an option");
                run.ClickHit("close-overlay"); run.Tick("source-inspection-returned-to-inline-actions");
                Check(run.View.Overlay.Length == 0 && run.View.Match!.Decision!.Id == sourceDecision
                    && run.View.Selections.Count == 0 && run.Engine.Replies.Count == 0
                    && run.Frame.Hits.Any(hit => hit.Id == "choice:17")
                    && run.Frame.Cards.Any(card => card.Id == choiceSource.VisualId && card.Zone == "Battlefield"),
                    "Closing inspection of the actual source restores the same unanswered inline actions without activating or replacing them");
                run.ClickCard("hand-b"); run.Settle("unrelated-hand-reading-during-ability");
                Check(run.Engine.Replies.Count == 0 && run.View.Match!.Decision!.Id == sourceDecision
                    && (run.View.Overlay == "inspect" || run.Frame.Cards.Any(card => card.Id == "hand-b" && card.Focused)),
                    "Clicking an unrelated selectable hand card during an ability choice only reads it and cannot submit a different card action");
                if (run.View.Overlay == "inspect") run.ClickHit("close-overlay");
                else {
                    run.Input(new(20, 60), label: "dismiss-unrelated-reader", keys: new(Keys.Escape));
                    run.Tick("unrelated-reader-dismissed");
                }
                var handTarget = run.Frame.Cards.Single(card => card.Id == "hand-b" && card.Zone == "Hand");
                var handPoint = run.PointFor(run.Hit(handTarget.Hit.Id));
                run.Input(handPoint, left: ButtonState.Pressed, label: "press-unrelated-hand-during-ability");
                run.Input(new(800, 360), left: ButtonState.Pressed, label: "drag-unrelated-hand-during-ability");
                run.Input(new(800, 360), label: "release-unrelated-hand-during-ability");
                Check(run.Engine.Replies.Count == 0 && !run.View.Busy && run.View.Match!.Decision!.Id == sourceDecision
                    && run.View.Match.Viewer!.Zone("Hand").Cards.Any(card => card.VisualId == "hand-b"),
                    "Dragging an unrelated hand card cannot bypass the pending ability choice or move that card out of hand");
                run.ClickHit("choice:17");
                run.Until(() => !run.View.Busy && run.Engine.Replies.Count == 1, "inline-ability-choice-accepted");
                Check(run.Engine.Replies.Single() is ChooseOptions compactReply
                    && compactReply.GameId == sourceGame && compactReply.DecisionId == sourceDecision && compactReply.Choices!.SequenceEqual([17]),
                    "One explicit inline ability action submits exactly its original index in the current scope without a separate confirmation");
                var sourceSelection = ((AbilityChoicePayload)sourcePrompt.Payload).Selection;
                run.Present(sourceChoice with { Decision = sourcePrompt with { Payload = new OrderingPayload(sourceSelection) } });
                run.Tick("ordered-source-choice-gallery-fallback");
                run.ClickHit("choice:17");
                Check(!run.Frame.Hits.Any(hit => hit.Id is "choicesfilter" or "choicesprev" or "choicesnext") && run.Frame.Hits.Any(hit => hit.Id == "choicesclear")
                    && run.Frame.Hits.Any(hit => hit.Id == "choicesdone") && run.View.Selections.SequenceEqual([17])
                    && run.Engine.Replies.Count == 1,
                    "A sparse ordered source choice retains staged selection and confirmation without irrelevant search or pagination");
                run.Present(sourceChoice with { Decision = sourcePrompt with {
                    Payload = new AbilityChoicePayload(new ChoiceSelection(sourceSelection.Choices.Select(choice => choice with {
                        Detail = string.Join(" ", Enumerable.Repeat("This authoritative ability detail must remain available without being discarded to fit a compact panel.", 40))
                    }).ToImmutableArray(), sourceSelection.Range, sourceSelection.Disclosures))
                } });
                run.Tick("long-ability-detail-inline");
                Check(!run.Frame.Hits.Any(hit => hit.Id is "close-overlay" or "choicesfilter" or "choicesclear" or "choicesdone")
                    && run.Frame.Cards.Any(card => card.Id == choiceSource.VisualId && card.Zone == "Battlefield")
                    && run.Frame.Cards.Any(card => card.Id == "hand-a" && card.Zone == "Hand") && run.Engine.Replies.Count == 1,
                    "Long ability detail stays on the actual board without replacing its source and hand with a gallery or submitting an action");
                string longDecision = run.View.Match!.Decision!.Id;
                var pageDeadline = Stopwatch.StartNew();
                while (!run.Frame.Hits.Any(hit => hit.Id == "choice:42")) {
                    if (pageDeadline.Elapsed > TimeSpan.FromSeconds(5)) throw new TimeoutException("The second original inline ability action was not reachable through its pages");
                    run.ClickHit("choicesnext");
                }
                run.ClickHit("choice:42");
                run.Until(() => !run.View.Busy && run.Engine.Replies.Count == 2, "expanded-ability-choice-accepted");
                Check(run.Engine.Replies.Count == 2 && run.Engine.Replies[^1] is ChooseOptions expandedReply
                    && expandedReply.GameId == sourceGame && expandedReply.DecisionId == longDecision && expandedReply.Choices!.SequenceEqual([42]),
                    "A long-detail ability row keeps the same direct action intent and submits its exact original index once");
                int privacyReplies = run.Engine.Replies.Count;
                run.Present(beforeSourceChoice); run.Tick("source-choice-restored-priority");
                run.ClickCard("hand-a"); run.Settle("public-reader-before-revocation");
                var snapshot = run.Engine.State;
                run.Present(snapshot with {
                    States = [new("day-night", "Night", "status", null, null, "It is night for the whole table.", "day-night")],
                    Players = snapshot.Players.Select(player => player.Id != 0 ? player : player with {
                        Mana = ImmutableDictionary<string, int>.Empty.Add("U", 3), Zones = player.Zones.Select(zone => zone.Name != "Hand" ? zone : zone with {
                            Cards = zone.Cards.Where(card => card.VisualId != "hand-a").ToImmutableArray(), Count = zone.Count - 1
                        }).ToImmutableArray()
                    }).ToImmutableArray()
                });
                run.Settle("night-and-revoked-face");
                Check(Text(run.Frame).Contains("Night") && !Text(run.Frame).Contains("Day")
                    && run.View.ManaPoolBadge(0) is { Total: 3 } mana && mana.Parts.All(part => part.Key != "C")
                    && mana.Parts.Any(part => part.Key == "U" && part.Amount == "3"),
                    "Generic table transitions and authoritative mana replacement reach the next production frame");
                Check(!run.Frame.Cards.Any(card => card.Id == "hand-a")
                    && !run.Frame.Hits.Any(hit => hit.Card?.VisualId == "hand-a")
                    && !Text(run.Frame).Any(text => text.Contains("Public hand alpha"))
                    && !run.Frame.Hits.Any(hit => hit.Id == "read-card-action"),
                    "Visibility revocation removes the former face, reader, action and rendered text from the current frame");
                run.Present(run.Engine.State with { States = [] }); run.Tick("table-mechanic-ended");
                Check(!run.Frame.Hits.Any(hit => hit.Id.StartsWith("table-state:", StringComparison.Ordinal))
                    && !Text(run.Frame).Contains("Night") && run.Engine.Replies.Count == privacyReplies,
                    "Removing table state clears its old controls and labels without inventing a game command");
            }

            var orderedCards = Example() with { Decision = new Decision("", new DecisionContext(Source: new DecisionSource(Card: Example().Viewer!.Zone("Battlefield").Cards.Single(), ControllerId: 0)), new OrderingPayload(new ChoiceSelection([new(7, "First private card", new() { Name = "First private card", Type = "Sorcery" }),
                    new(31, "Second private card", new() { Name = "Second private card", Type = "Sorcery" }),
                    new(9, "Third private card", new() { Name = "Third private card", Type = "Sorcery" })], new SelectionRange(3, 3), []))) };
            using (var run = new Runner(profile, "sparse-private-order", orderedCards, trace, performance)) {
                run.Tick("private-order-open");
                Check(new[] { "choice:7", "choice:31", "choice:9", "close-overlay", "choicesclear" }.All(id => run.Frame.Hits.Any(hit => hit.Id == id))
                    && run.View.Selections.SequenceEqual([7, 31, 9])
                    && !run.Frame.Hits.Any(hit => hit.Id is "choicesfilter" or "choicesprev" or "choicesnext")
                    && !Text(run.Frame).Any(text => text.StartsWith("Page ", StringComparison.Ordinal))
                    && Text(run.Frame).Contains("Choose an order") && Text(run.Frame).Contains("SOURCE")
                    && Text(run.Frame).Contains("Public ward creature") && run.Engine.Replies.Count == 0,
                    "Three private card choices retain their supplied draft order, scoped source and battlefield return without irrelevant search, pagination or a submitted answer");
                run.ClickHit("choicesclear");
                Check(run.View.Selections.Count == 0 && run.Engine.Replies.Count == 0,
                    "Reset order clears only the local draft while preserving the unanswered private decision");
                run.ClickHit("choice:9"); run.ClickHit("choice:7"); run.ClickHit("choice:31");
                Check(run.View.Selections.SequenceEqual([9, 7, 31]) && run.Frame.Hits.Any(hit => hit.Id == "choicesdone")
                    && Text(run.Frame).Contains("ORDER 1") && Text(run.Frame).Contains("ORDER 2") && Text(run.Frame).Contains("ORDER 3")
                    && run.Engine.Replies.Count == 0,
                    "The actual card objects retain visible position badges and original selection order until explicit commitment");
                string game = run.View.Match!.Id, decision = run.View.Match.Decision!.Id;
                run.ClickHit("choicesdone"); run.Until(() => !run.View.Busy && run.Engine.Replies.Count == 1, "private-order-committed");
                Check(run.Engine.Replies.Single() is OrderOptions command && command.GameId == game && command.DecisionId == decision
                        && command.Choices.SequenceEqual([9, 7, 31]),
                    "Decluttering a private ordered choice preserves one exact scoped ordered command and its explicit final commitment");
                var many = orderedCards with { Decision = orderedCards.Decision! with {
                    Payload = new OptionsPayload(new ChoiceSelection(Enumerable.Range(0, 8).Select(index => new Choice(100 + index, "Private card " + index,
                        new() { Name = "Private card " + index, Type = "Sorcery" })).ToImmutableArray(), new SelectionRange(1, 1))) } };
                run.Present(many); run.Tick("large-private-choice");
                Check(run.Frame.Hits.Any(hit => hit.Id == "choicesfilter") && run.Frame.Hits.Any(hit => hit.Id == "choicesnext"),
                    "A genuinely larger private choice keeps search and navigation available");
                run.ClickHit("choicesnext"); run.ClickHit("choice:107");
                Check(run.View.Selections.SequenceEqual([107]) && run.Engine.Replies.Count == 1,
                    "The last private option remains reachable on another page without changing its original index or submitting on selection");
            }

            using (var run = new Runner(profile, "complete-dense-battlefield", DenseExample(), trace, performance)) {
                run.View.SetTableStudy(true);
                run.Tick("dense-all-seats");
                var cards = run.Frame.Cards.Where(card => card.Zone == "Battlefield").ToArray();
                Check(cards.Length == 80 && cards.Select(card => card.Id).Distinct().Count() == 80
                    && run.Frame.Scene!.Seats.All(seat => seat.Battlefield.Sum(cluster => cluster.Cards.Length) == 20),
                    "The normal production battlefield and prepared frame retain all eighty public occurrences");
                Check(cards.All(card => run.Frame.Hits.Count(hit => hit.Card != null && CardViews.Identity(hit.Card) == card.Id && hit.Zone == "Battlefield") == 1),
                    "Every crowded occurrence publishes one canonical card hit rather than duplicate targets");
                var hidden = cards.Single(card => card.Id == "dense-1-19");
                run.ClickCard(hidden.Id); run.Settle("anonymous-public-permanent");
                Check(!run.Frame.Cards.Any(card => card.Id == hidden.Id && card.Focused)
                    && hidden.Card.FaceDown && hidden.Card.VisualId.Length == 0 && hidden.Card.Text.Length == 0
                    && run.Engine.Replies.Count == 0,
                    "A dense anonymous face remains reachable without opening its hidden identity or issuing an action");
            }
        } catch (Exception exception) {
            error = exception.ToString(); throw;
        } finally {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(Path.Combine(profile, "headless-presentation-trace.json"), JsonSerializer.Serialize(trace, options));
            File.WriteAllText(Path.Combine(profile, "headless-presentation-results.json"), JsonSerializer.Serialize(new {
                passed = error == null, checks, error, performance, group = group ?? "all",
                scope = "Production application composition and pointer input; controlled projected-state connection, no rules simulation or GPU."
            }, options));
        }
    }

    private static string[] Text(PresentationFrame frame) => frame.Drawing.Commands.Select(command => command switch {
        DrawCommand.Text text => text.Value,
        DrawCommand.CenterText text => text.Value,
        _ => null
    }).Where(text => text != null).Cast<string>().ToArray();
    private static string[] Fingerprint(DrawingFrame frame) => frame.Commands.Select(command => command is DrawCommand.Polygon polygon
        ? polygon.Color.PackedValue + ":" + string.Join(";", polygon.Points.Select(point => $"{point.X:R},{point.Y:R}"))
        : command.ToString()).ToArray();

    private sealed class Runner : IDisposable
    {
        private readonly PresentationRun application;
        private readonly string scenario;
        private readonly List<object> trace, performance;
        private readonly List<double> updateMilliseconds = [];
        private readonly Point viewport = new(1600, 900);
        private double seconds => application.Elapsed.TotalSeconds;
        private Point pointer = new(20, 60);
        internal InteractionScenarioEngine Engine { get; } = new();
        internal TableApplication.Probe View => application.View;
        internal PresentationFrame Frame { get; private set; } = null!;

        internal Runner(string profile, string scenario, GameSnapshot state, List<object> trace, List<object> performance,
            ObservationDeliveryMode delivery = ObservationDeliveryMode.External, bool reducedMotion = true)
        {
            this.scenario = scenario; this.trace = trace; this.performance = performance;
            string directory = Path.Combine(profile, scenario); Directory.CreateDirectory(directory);
            new PlayPreferences { Automatic = false, ReducedMotion = reducedMotion, Sounds = false, TextScale = 1.3f,
                Stops = scenario == "reader-drag-over-control" ? ["MAIN1"] : [] }.Save(directory);
            Engine.Present(state);
            application = new(TestTableServices.For(Engine), directory, Engine.State, viewport, delivery);
        }
        internal PresentationFrame Tick(string label) => Input(pointer, label: label);
        internal PresentationFrame Input(Point point, ButtonState left = ButtonState.Released,
            ButtonState right = ButtonState.Released, string label = "input", KeyboardState? keys = null, ButtonState middle = ButtonState.Released,
            bool active = true)
        {
            pointer = point;
            var timer = Stopwatch.StartNew();
            application.Tick(TimeSpan.FromSeconds(1.0 / 60), new(point.X, point.Y, 0, left, middle, right, ButtonState.Released, ButtonState.Released), keys ?? new(), active: active);
            timer.Stop(); updateMilliseconds.Add(timer.Elapsed.TotalMilliseconds);
            return ReadFrame(label);
        }
        internal PresentationFrame ReadFrame(string label)
        {
            Frame = application.ReadFrame();
            trace.Add(new { scenario, label, seconds, revision = View.Match?.Revision, decision = View.Match?.Decision?.Id,
                commands = Frame.Drawing.Commands.Count, cards = Frame.Cards.Count, hits = Frame.Hits.Count,
                replies = Engine.Replies.Count, text = Text(Frame) });
            if (View.Error.Length > 0) throw new InvalidOperationException(View.Error);
            return Frame;
        }
        internal void Settle(string label) { Tick(label + "-restore"); Tick(label + "-settled"); }
        internal void Present(GameSnapshot state) { Engine.Present(state); QueueExact(Engine.State); }
        internal void QueueExact(GameSnapshot state) => application.QueueObservation(state);
        internal void Deactivate() => application.Deactivate();
        internal TableHit Hit(string id) => Frame.Hits.LastOrDefault(hit => hit.Id == id)
            ?? throw new InvalidOperationException("Missing production input target: " + id);
        internal void ClickHit(string id) { var point = PointFor(Hit(id)); Input(point, left: ButtonState.Pressed, label: "press-" + id); Input(point, label: "release-" + id); }
        internal void ClickCard(string id, bool originalHandSlot = false, bool right = false)
        {
            var card = Frame.Cards.Single(card => card.Id == id);
            var hit = Frame.Hits.Last(item => item.Id == card.Hit.Id && item.Scope == card.Hit.Scope);
            var point = originalHandSlot ? card.Rest.Point(.5f, .1f).ToPoint() : PointFor(hit);
            if (View.HitAt(point)?.Id != hit.Id) throw new InvalidOperationException("Card is covered at its original pointer target: " + id);
            Input(point, left: right ? ButtonState.Released : ButtonState.Pressed,
                right: right ? ButtonState.Pressed : ButtonState.Released, label: "press-card-" + id);
            Input(point, label: "release-card-" + id);
        }
        internal (Pose Reader, Pose Anchor, Point Drop) DragReaderCard(string id)
        {
            ClickCard(id); Settle("reader-before-drag");
            var card = Frame.Cards.Single(card => card.Id == id);
            var start = card.Display.Center.ToPoint();
            if (!card.Focused || View.HitAt(start)?.Card?.VisualId != id)
                throw new InvalidOperationException("The expanded card face is not exposed for a reader-origin drag: " + id);
            var drop = start + new Point(80, -20);
            Input(start, left: ButtonState.Pressed, label: "press-reader-face-" + id);
            Input(drop, left: ButtonState.Pressed, label: "deliberate-reader-drag-" + id);
            return (card.Display, card.Rest, drop);
        }
        internal Point PointFor(TableHit hit) => TryPointFor(hit, out var point) ? point
            : throw new InvalidOperationException("No exposed production pointer point for " + hit.Id);
        internal bool TryPointFor(TableHit hit, out Point point)
        {
            bool Matches(Point candidate) => candidate.X >= 0 && candidate.Y >= 0 && candidate.X < viewport.X && candidate.Y < viewport.Y
                && View.HitAt(candidate) is { } actual && actual.Id == hit.Id && actual.Scope == hit.Scope;
            point = new(Math.Clamp(hit.Bounds.Center.X, 0, viewport.X - 1), Math.Clamp(hit.Bounds.Center.Y, 0, viewport.Y - 1));
            if (Matches(point)) return true;
            for (int y = Math.Max(0, hit.Bounds.Top); y < Math.Min(viewport.Y, hit.Bounds.Bottom); y++)
                for (int x = Math.Max(0, hit.Bounds.Left); x < Math.Min(viewport.X, hit.Bounds.Right); x++) {
                    var candidate = new Point(x, y);
                    if (Matches(candidate)) { point = candidate; return true; }
                }
            return false;
        }
        internal void Until(Func<bool> ready, string label)
        {
            var deadline = Stopwatch.StartNew();
            while (!ready()) {
                if (deadline.Elapsed > TimeSpan.FromSeconds(5)) throw new TimeoutException(label);
                Tick(label + "-pump"); Thread.Yield();
            }
            Tick(label);
        }
        public void Dispose()
        {
            performance.Add(new { scenario, frames = updateMilliseconds.Count,
                updateMilliseconds = updateMilliseconds.Sum(),
                meanUpdateMilliseconds = updateMilliseconds.Count == 0 ? 0 : updateMilliseconds.Average(),
                note = "Update includes input, session pumping and frame preparation; this is not GPU frame rate." });
            application.Dispose();
        }
    }

    private static GameSnapshot Example()
    {
        Card Card(string id, string name) => new() { VisualId = id, CombatId = id, Name = name,
            Type = "Creature", Power = 2, Toughness = 2, Selectable = true };
        var hand = new[] { Card("hand-a", "Public hand alpha"), Card("hand-b", "Public hand beta") };
        var ward = Card("public-ward", "Public ward creature") with { States = [
            new("ward-two", "Ward {2}", "ability", 2, null, "Each instance is an effective public ability.", "ward"),
            new("protection-blue", "Protection from blue", "ability", 1, null, "A public qualified protection ability.", "protection")
        ] };
        var players = Enumerable.Range(0, 4).Select(seat => new Player(seat, seat == 0 ? "You" : "Opponent " + seat,
            40, seat == 0, false, seat == 0 ? ImmutableDictionary<string, int>.Empty.Add("C", 2) : ImmutableDictionary<string, int>.Empty, [
                new("Hand", seat == 0 ? 2 : 7, seat == 0 ? hand.ToImmutableArray() : [], null),
                new("Battlefield", seat == 0 ? 1 : 0, seat == 0 ? [ward] : [], null),
                new("Command", 0, [], null), new("Library", 80, [], null), new("Graveyard", 0, [], null), new("Exile", 0, [], null)
            ]) { States = seat == 0 ? [new("future-track", "Momentum", "progress", 6, 6, "An unfamiliar public track.")] : [] }).ToArray();
        return new("headless-production", "playing", null, null, 0, 4, "Main phase", "MAIN1", 0, players.ToImmutableArray(), [], null,
            new Decision("", new DecisionContext(Message: "You have priority."), new PriorityPayload(new DecisionReply("Confirm", true), null, CanAutoPass: false, QuietYieldToken: "", Abilities: []))) {
                States = [new("day-night", "Day", "status", null, null, "It is day for the whole table.", "day-night")]
            };
    }
    private static GameSnapshot DenseExample()
    {
        var source = Example();
        return source with { Id = "headless-dense", Players = source.Players.Select(player => player with {
            Zones = player.Zones.Select(zone => zone.Name != "Battlefield" ? zone : zone with { Count = 20,
                Cards = Enumerable.Range(0, 20).Select(index => new Card { VisualId = player.Id == 1 && index == 19 ? "" : $"dense-{player.Id}-{index}", CombatId = $"dense-{player.Id}-{index}",
                    Name = player.Id == 1 && index == 19 ? "Face-down card" : $"Public creature {player.Id}/{index}",
                    FaceDown = player.Id == 1 && index == 19, Type = "Creature", Power = 2 + index, Toughness = 3 + index }).ToImmutableArray()
            }).ToImmutableArray()
        }).ToImmutableArray() };
    }
}
