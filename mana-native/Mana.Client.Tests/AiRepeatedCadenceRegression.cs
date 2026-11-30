using System.Collections.Immutable;
using Mana.AI;
using Mana.Client;
using Mana.Contracts;

// Authored provider/receipt journey, not a Magic rules simulator. The actual
// host, timed cadence, fresh policy inputs and both human client lanes run here.
internal static class AiRepeatedCadenceRegression
{
    internal static async Task RunAsync(Action<bool, string> check)
    {
        AiGameTimeRegression.Run(check);
        await MixedTable(check);
        await Boundaries(check);
        await AgedPublicParent(check);
        await PaymentAndRequiredChoice(check);
        await PaymentWithRollingHistory(check);
        await QueuedInternalChoices(check);
    }

    private static async Task QueuedInternalChoices(Action<bool, string> check)
    {
        // Actual player history showed one Temple of Silence trigger entering
        // Resolution/Cost/Resolution with no intervening public event. This
        // authored equivalent uses no private card faces or captured handles.
        var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
        var provider = new QueueProvider(1) { Transform = state => QueuedStep(state, ExecutionStep.Stack) };
        var policy = new Passing();
        await using var host = new AiTableHost(provider, _ => policy, 42, pacing: pace);
        await host.StepAsync(); await provider.PassHuman(0); await provider.PassHuman(1);
        clock.Advance(TimeSpan.FromSeconds(2));
        foreach (var step in new[] { ExecutionStep.Resolution, ExecutionStep.Cost, ExecutionStep.Choice }) {
            provider.Transform = state => QueuedStep(state, step);
            await host.StepAsync();
            check(provider.BotCommands == 0 && policy.Evaluations == 0 && !pace.Ready("cadence-game", 2),
                "An already announced queued " + step + " step preserves the unfinished initial beat without evaluating a bot early");
        }
        clock.Advance(TimeSpan.FromSeconds(.4)); await host.StepAsync();
        check(provider.BotCommands == 1 && policy.Evaluations == 1 && pace.Ready("cadence-game", 2),
            "Internal queued choices consume only the original remaining0.4s instead of restarting another2.4s beat");
        provider.Transform = state => QueuedStep(state, ExecutionStep.Resolution);
        await host.StepAsync();
        check(provider.BotCommands == 2 && provider.BotDecisionIds.Distinct().Count() == 2
                && clock.Elapsed == TimeSpan.FromSeconds(2.4) && host.LastFault == null,
            "After the original beat another internal queued step lets the actual host answer fresh authority without waiting again");
        await host.StepAsync();
        check(!pace.Ready("cadence-game", 2),
            "The same queued trigger's actual resolved event and departure still receive a new readable beat");
        clock.Advance(TimeSpan.FromSeconds(2.4));
        provider.Transform = state => state with {
            Stack = [new("New public ability", "Newly announced", StackActionKind.TriggeredAbility, state.Players[0].Zone("Battlefield").Cards[0]) {
                Id = "fresh-stack", ExecutionId = "fresh-execution", ControllerId = 0 }],
            Executions = state.Executions! with {
                Occurrences = state.Executions.Occurrences.Add(new("fresh-execution", "fresh-execution", ExecutionKind.Trigger, ExecutionStep.Stack) {
                    ActorPlayerId = 0, SourceCardId = "source" }) }
        };
        await host.StepAsync();
        check(!pace.Ready("cadence-game", 2),
            "A newly arrived public ability keeps its own full announcement after internal queued choices");

        foreach (string change in new[] { "event", "retarget", "reorder", "source", "actor", "parent", "root", "kind",
            "unknown-source", "unknown-actor", "unknown-queue-kind", "preparation", "terminal", "cancelled", "unqueued" }) {
            var boundaryClock = new Clock(); var boundaryPace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), boundaryClock);
            var boundary = new QueueProvider(2) { Transform = state => QueuedBoundary(state, change, false) };
            await using var boundaryHost = new AiTableHost(boundary, _ => new Passing(), 42, pacing: boundaryPace);
            await boundaryHost.StepAsync(); await boundary.PassHuman(0); await boundary.PassHuman(1);
            boundaryClock.Advance(TimeSpan.FromSeconds(2));
            boundary.Transform = state => QueuedBoundary(state, change, true);
            await boundaryHost.StepAsync(); boundaryClock.Advance(TimeSpan.FromSeconds(.4)); await boundaryHost.StepAsync();
            check(boundary.BotCommands == 0 && !boundaryPace.Ready("cadence-game", 2),
                "A queued internal-step optimization retains the new ordinary beat for " + change);
            boundaryClock.Advance(TimeSpan.FromSeconds(2)); await boundaryHost.StepAsync();
            check(boundary.BotCommands == 1 && boundaryHost.LastFault == null,
                "The conservative " + change + " boundary answers fresh authority after its own complete beat without restarting on unchanged polls");
        }
    }

    private static GameSnapshot QueuedStep(GameSnapshot state, ExecutionStep step) => state with {
        Stack = state.Stack.Select(item => item with { Repetition = null }).ToImmutableArray(),
        Executions = state.Executions! with {
            Occurrences = state.Executions.Occurrences.Select(item => item.Step == ExecutionStep.Complete ? item : item with { Step = step }).ToImmutableArray()
        }
    };

    private static GameSnapshot QueuedBoundary(GameSnapshot state, string change, bool changed)
    {
        var result = QueuedStep(state, changed ? ExecutionStep.Resolution : ExecutionStep.Stack);
        var frame = result.Executions!;
        var first = frame.Occurrences[0];
        if (change == "unknown-source") first = first with { SourceCardId = null };
        if (change == "unknown-actor") first = first with { ActorPlayerId = null };
        if (change == "unknown-queue-kind") result = result with { Stack = result.Stack.SetItem(0, result.Stack[0] with { Kind = StackActionKind.Ability }) };
        if (changed) {
            first = change switch {
                "source" => first with { SourceCardId = "different-public-source" },
                "actor" => first with { ActorPlayerId = 1 },
                "parent" => first with { ParentId = frame.Occurrences[1].Id },
                "root" => first with { BudgetRootId = frame.Occurrences[1].Id },
                "kind" => first with { Kind = ExecutionKind.Activation },
                "preparation" => first with { Step = ExecutionStep.Preparation },
                "terminal" => first with { Step = ExecutionStep.Complete, Outcome = ExecutionOutcome.Resolved },
                "cancelled" => first with { Step = ExecutionStep.Complete, Outcome = ExecutionOutcome.Cancelled },
                _ => first
            };
            if (change == "event") result = result with {
                Activity = result.Activity.Add(new(99, 7, "MAIN1", "draw", 0, "An actual public draw", null, null) {
                    ExecutionId = first.Id, ExecutionStep = ExecutionStep.Resolution }) };
            if (change == "retarget") result = Alter(result, "retarget");
            if (change == "reorder") result = Alter(result, "reorder");
        }
        result = result with { Executions = frame with { Occurrences = frame.Occurrences.SetItem(0, first) } };
        if (change == "unqueued") result = result with {
            Executions = result.Executions with {
                Occurrences = result.Executions.Occurrences.Add(new("outside-queue", "outside-queue", ExecutionKind.Activation,
                    changed ? ExecutionStep.Resolution : ExecutionStep.Stack) { ActorPlayerId = 0, SourceCardId = "source" }) },
            Activity = result.Activity.Add(new(99, 7, "MAIN1", "ability", 0, "An independent public execution", "source", null) {
                ExecutionId = "outside-queue", ExecutionStep = ExecutionStep.Stack })
        };
        return result;
    }

    private static async Task AgedPublicParent(Action<bool, string> check)
    {
        foreach (bool reparent in new[] { false, true }) {
            var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
            var provider = new QueueProvider(3) { Transform = state => PublicParents(state, "initial") };
            await using var host = new AiTableHost(provider, _ => new Passing(), 42, pacing: pace);
            await host.StepAsync(); await provider.PassHuman(0); await provider.PassHuman(1);
            clock.Advance(TimeSpan.FromSeconds(2.4));
            provider.Transform = state => PublicParents(state, reparent ? "reparent" : "aged");
            await host.StepAsync();
            check(provider.BotCommands == (reparent ? 0 : 1) && host.LastFault == null,
                reparent ? "Contradictory known reparenting of an original captured trigger starts an ordinary readable beat"
                    : "An original trigger retains its previously disclosed immutable parent when that parent's event ages out of the public activity tail");
        }
    }

    private static GameSnapshot PublicParents(GameSnapshot state, string stage)
    {
        var basis = state.Executions!.Occurrences[0];
        var first = basis with { Id = "public-parent-a", BudgetRootId = "public-parent-a", Kind = ExecutionKind.Activation,
            Step = ExecutionStep.Complete, Outcome = ExecutionOutcome.Resolved };
        var second = first with { Id = "public-parent-b", BudgetRootId = "public-parent-b" };
        var occurrences = state.Executions.Occurrences.Select((item, index) => item with {
            ParentId = stage == "reparent" && index == 0 ? second.Id : first.Id }).ToImmutableArray().Add(first).Add(second);
        var firstEvent = new ActivityEntry(1, 7, "MAIN1", "resolved", 0, "Previously announced parent", "source", null) {
            ExecutionId = first.Id, ExecutionStep = ExecutionStep.Complete };
        var secondEvent = firstEvent with { Id = 2, ExecutionId = second.Id };
        return state with { Executions = state.Executions with { Occurrences = occurrences },
            Activity = (stage == "aged" ? ImmutableArray<ActivityEntry>.Empty : [firstEvent]).Add(secondEvent)
                .AddRange(state.Activity.Select(item => item with { Id = item.Id + 2 })) };
    }

    private static async Task MixedTable(Action<bool, string> check)
    {
        var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
        var provider = new QueueProvider(50); var policy = new Passing();
        await using var host = new AiTableHost(provider, _ => policy, 42, pacing: pace);
        var humans = Enumerable.Range(0, 2).Select(seat => new ClientSession(provider.Human(seat))).ToArray();
        var intents = new FiniteResolutionIntent?[2];
        await host.StepAsync();
        for (int seat = 0; seat < 2; seat++) {
            humans[seat].Accept(provider.View(seat));
            intents[seat] = FiniteResolutionIntent.TryArm(provider.View(seat), provider.View(seat).Stack.Select(item => item.Id));
            humans[seat].AdvanceFinite(intents[seat]!, (before, after) => after.Revision > before.Revision);
            await Pump(humans[seat]);
        }
        await host.StepAsync(); clock.Advance(TimeSpan.FromSeconds(2.39)); await host.StepAsync();
        check(provider.BotCommands == 0 && policy.Evaluations == 0,
            "A mixed two-human/two-AI finite queue retains the shipping2.4s initial readable beat without evaluating or caching a bot answer early");
        clock.Advance(TimeSpan.FromSeconds(.01));
        for (int tick = 0; provider.Completed < 50 && tick < 300; tick++) {
            await host.StepAsync();
            foreach (int seat in Enumerable.Range(0, 2)) {
                humans[seat].Accept(provider.View(seat));
                if (intents[seat]!.IsActive && !humans[seat].Busy && humans[seat].State?.Decision?.Payload is PriorityPayload) {
                    humans[seat].AdvanceFinite(intents[seat]!, (before, after) => after.Revision > before.Revision);
                    await Pump(humans[seat]);
                }
            }
        }
        foreach (int seat in Enumerable.Range(0, 2)) { humans[seat].Accept(provider.View(seat)); humans[seat].Close(); }
        check(provider.Completed == 50 && provider.BotCommands == 100 && provider.HumanCommands == 100
                && intents.All(intent => intent!.Progress is { CompletedCount: 50, ResolvedCount: 50 })
                && host.LastFault == null && clock.Elapsed == TimeSpan.FromSeconds(2.4),
            "Fifty certified triggers round-trip through two human finite executors and two actual bot host seats after one initial beat, without multiplying2.4s per trigger");
        check(policy.Evaluations == provider.BotCommands && provider.BotDecisionIds.Distinct().Count() == 100
                && provider.Commands.All(command => command is PassPriority),
            "Repeated cadence only changes waiting: every bot re-observes, evaluates and submits one fresh legal priority answer; no server grant or stored answer is used");
    }

    private static async Task Boundaries(Action<bool, string> check)
    {
        foreach (string change in new[] { "response", "retarget", "reorder", "source", "controller", "outside", "unknown-parent", "private-parent", "mana-consequence" }) {
            var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
            var provider = new QueueProvider(3);
            await using var host = new AiTableHost(provider, _ => new Passing(), 42, pacing: pace);
            await host.StepAsync(); await provider.PassHuman(0); await provider.PassHuman(1);
            clock.Advance(TimeSpan.FromSeconds(2.4));
            provider.Transform = state => Alter(state, change);
            await host.StepAsync();
            check(provider.BotCommands == 0 && !pace.Ready("cadence-game", 2),
                "A captured host cadence keeps an ordinary new readable beat for " + change + " instead of inheriting the prior group's elapsed time");
        }
        foreach (string change in new[] { "choice", "action", "phase", "mana", "private-choice" }) {
            var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
            var provider = new QueueProvider(3); var policy = new Passing();
            await using var host = new AiTableHost(provider, _ => policy, 42, pacing: pace);
            await host.StepAsync(); await provider.PassHuman(0); await provider.PassHuman(1);
            clock.Advance(TimeSpan.FromSeconds(2));
            provider.Transform = state => Alter(state, change);
            await host.StepAsync();
            check(provider.BotCommands == 0 && policy.Evaluations == 0,
                "A " + change + " scope change preserves the unfinished announcement beat without evaluating a bot answer early");
            clock.Advance(TimeSpan.FromSeconds(.4)); await host.StepAsync();
            check(provider.BotCommands == 1 && policy.Evaluations == 1 && pace.Ready("cadence-game", 2),
                "A " + change + " scope change does not add another2.4s pause before the freshly observed bot decision");
            await host.StepAsync(); await host.StepAsync();
            check(provider.BotCommands == 2 && !pace.Ready("cadence-game", 2) && host.LastFault == null,
                "A " + change + " scope change retires the captured cohort without recapturing it on unchanged polls; the next actual resolution has a fresh readable beat");
        }
        foreach (string change in new[] { "mana", "private-choice", "phase" }) {
            var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
            static GameSnapshot EmptyTable(GameSnapshot state) => state with {
                Stack = [], Activity = [], Executions = new(1, 0, [], []) };
            var provider = new QueueProvider(3) { Transform = EmptyTable };
            await using var host = new AiTableHost(provider, _ => new Passing(), 42, pacing: pace);
            await host.StepAsync(); await provider.PassHuman(0); await provider.PassHuman(1);
            provider.Transform = state => Alter(EmptyTable(state), change);
            await host.StepAsync();
            check(provider.BotCommands == 1 && pace.Ready("cadence-game", 2) && clock.Elapsed == TimeSpan.Zero,
                "An otherwise quiet empty table needs no first announcement delay for a " + change + " scope change");
        }
        foreach (string control in new[] { "unchanged", "translated", "known-parent", "private-preparation" }) {
            var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
            var provider = new QueueProvider(3);
            await using var host = new AiTableHost(provider, _ => new Passing(), 42, pacing: pace);
            await host.StepAsync(); await provider.PassHuman(0); await provider.PassHuman(1);
            clock.Advance(TimeSpan.FromSeconds(2.4)); provider.Transform = state => Alter(state, control);
            await host.StepAsync();
            check(provider.BotCommands == 1 && host.LastFault == null,
                "Typed host cadence preserves its elapsed beat for " + control + ", without using display prose or a shared root as ancestry");
        }
        foreach (bool legacy in new[] { false, true }) {
            var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
            var provider = new QueueProvider(legacy ? 3 : 257);
            if (legacy) provider.Transform = state => state with { StackActionVersion = null, ResolutionChoiceVersion = null };
            await using var host = new AiTableHost(provider, _ => new Passing(), 42, pacing: pace);
            await host.StepAsync(); await provider.PassHuman(0); await provider.PassHuman(1);
            clock.Advance(TimeSpan.FromSeconds(2.4)); await host.StepAsync(); await host.StepAsync();
            await provider.PassHuman(0); await provider.PassHuman(1); await host.StepAsync();
            check(provider.BotCommands == 2 && !pace.Ready("cadence-game", 2),
                legacy ? "A provider without typed cadence evidence retains ordinary per-resolution timing"
                    : "A queue beyond256captured members keeps ordinary timing rather than widening a finite cadence cohort");
        }
    }

    private static GameSnapshot Alter(GameSnapshot state, string change)
    {
        if (change == "unchanged") return state;
        if (change == "translated") return state with { Stack = state.Stack.Select(item => item with { Name = "Other name", Text = "Other language" }).ToImmutableArray() };
        if (change == "retarget") return state with { Stack = state.Stack.SetItem(0, state.Stack[0] with { Targets = [new("player", "3", "Seat3", 3)] }) };
        if (change == "reorder") return state with { Stack = state.Stack.Reverse().ToImmutableArray() };
        if (change == "source") return state with { Stack = state.Stack.SetItem(0, state.Stack[0] with { Repetition = new("changed-source-terms", "source") }) };
        if (change == "controller") return state with {
            Stack = state.Stack.SetItem(0, state.Stack[0] with { ControllerId = 1 }),
            Executions = state.Executions! with { Occurrences = state.Executions.Occurrences.SetItem(0, state.Executions.Occurrences[0] with { ActorPlayerId = 1 }) } };
        if (change == "choice") return state with { ResolutionChoiceVersion = 2 };
        if (change == "action") return state with { StackActionVersion = 2 };
        if (change == "phase") return state with { PhaseKey = "MAIN2" };
        if (change == "mana-consequence") return Alter(state, "mana") with {
            Activity = state.Activity.Add(new(98, 7, "MAIN1", "tapped", state.ViewerId, "Mana source tapped", "own-source", null) {
                ExecutionId = "private-cost", ExecutionStep = ExecutionStep.Cost, Change = new("state", "tapped", 0, 1) })
            .Add(new(99, 7, "MAIN1", "damage", state.ViewerId, "Mana ability dealt public damage", "own-source", null) {
                ExecutionId = "private-cost", ExecutionStep = ExecutionStep.Complete }) };
        if (change is "mana" or "private-choice") {
            // MagicStack's immediate mana path emits MANA, not the ordinary
            // cast/resolved activity events. The source/choice guards change;
            // its private execution cannot become public cadence evidence.
            var privateExecution = new ExecutionOccurrence("private-cost", "private-cost",
                change == "mana" ? ExecutionKind.Mana : ExecutionKind.Spell,
                change == "mana" ? ExecutionStep.Complete : ExecutionStep.Choice) {
                    ActorPlayerId = state.ViewerId, SourceCardId = "own-source",
                    Outcome = change == "mana" ? ExecutionOutcome.Resolved : null };
            var viewer = state.Viewer!;
            var source = new Card { VisualId = "own-source", Type = "Land", Tapped = true };
            return state with {
                StackActionVersion = change == "mana" ? 2 : state.StackActionVersion,
                ResolutionChoiceVersion = change == "private-choice" ? 2 : state.ResolutionChoiceVersion,
                Players = state.Players.SetItem(state.Players.IndexOf(viewer), viewer with {
                    Mana = viewer.Mana.SetItem("G", 1), Zones = [new("Battlefield", 1, [source], null)] }),
                Executions = state.Executions! with { Occurrences = state.Executions.Occurrences.Add(privateExecution) }
            };
        }
        if (change == "outside") return state with { Activity = state.Activity.Add(new(99, 7, "MAIN1", "damage", 1, "Public unrelated damage", null, null)) };
        var original = state.Executions!.Occurrences[0];
        if (change == "private-preparation") return state with { Executions = state.Executions with {
            Occurrences = state.Executions.Occurrences.Add(original with { Id = "private-preparation", BudgetRootId = "private-preparation",
                Kind = ExecutionKind.Spell, Step = ExecutionStep.Preparation, Outcome = null }) } };
        if (change == "private-parent") {
            var hidden = original with { Id = "private-parent", ParentId = original.Id, Step = ExecutionStep.Resolution, Outcome = null };
            var child = original with { Id = "public-child", ParentId = hidden.Id, Step = ExecutionStep.Complete, Outcome = ExecutionOutcome.Resolved };
            return state with { Executions = state.Executions with { Occurrences = state.Executions.Occurrences.Add(hidden).Add(child) },
                Activity = state.Activity.Add(new(99, 7, "MAIN1", "resolved", 0, "Public child", "source", null) {
                    ExecutionId = child.Id, ExecutionStep = ExecutionStep.Complete }) };
        }
        var added = original with { Id = "new-execution", BudgetRootId = original.Id,
            ParentId = change == "known-parent" ? original.Id : null, Step = ExecutionStep.Complete, Outcome = ExecutionOutcome.Resolved };
        var next = state with { Executions = state.Executions with { Occurrences = state.Executions.Occurrences.Add(added) },
            Activity = state.Activity.Add(new(99, 7, "MAIN1", "resolved", 0, "Public effect", "source", null) {
                ExecutionId = added.Id, ExecutionStep = ExecutionStep.Complete }) };
        return change == "response" ? next with { Stack = state.Stack.Insert(0, state.Stack[0] with { Id = "fresh-response", ExecutionId = added.Id }),
            Executions = next.Executions with { Occurrences = next.Executions.Occurrences.SetItem(next.Executions.Occurrences.Length - 1,
                added with { BudgetRootId = added.Id, Step = ExecutionStep.Stack, Outcome = null }) } } : next;
    }

    private sealed class Clock : TimeProvider
    {
        internal TimeSpan Elapsed;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => Elapsed.Ticks;
        internal void Advance(TimeSpan value) => Elapsed += value;
    }
    private sealed class Passing : IAiPolicy
    {
        internal int Evaluations;
        public AiPolicyDescriptor Descriptor { get; } = new("cadence-only.v1", AiTasks.All);
        public Task<AiProposal> EvaluateAsync(AiDecisionRequest request, CancellationToken cancellation)
        {
            Evaluations++;
            return Task.FromResult<AiProposal>(new AiProposal.Answer(new PassPriority(request.Frame.State.Id,
                request.Frame.State.Decision!.Id), "fresh-priority"));
        }
    }

    private static async Task PaymentAndRequiredChoice(Action<bool, string> check)
    {
        var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
        var provider = new CostProvider();
        await using var host = new AiTableHost(provider, _ => new CasualCommanderPolicy(), 42, pacing: pace);
        await host.StepAsync(); clock.Advance(TimeSpan.FromSeconds(2)); await host.StepAsync();
        check(provider.Commands.Count == 0, "An actual bot payment input waits for the preceding public announcement's original readable beat");
        clock.Advance(TimeSpan.FromSeconds(.4)); await host.StepAsync();
        check(provider.Commands.LastOrDefault() is UseOfferedAction { Card: "mana-key-0", ActionId: "mana-0" },
            "After the original beat the shipping policy activates the exact currently offered mana source");
        await host.StepAsync(); await host.StepAsync(); await host.StepAsync();
        check(provider.Commands is [UseOfferedAction, UseOfferedAction { Card: "mana-key-1", ActionId: "mana-1" },
                PayMana { DecisionId: "cost-2" }, ChooseNumber { DecisionId: "cost-3", Value: 1 }]
                && clock.Elapsed == TimeSpan.FromSeconds(2.4) && host.LastFault == null,
            "Separate current mana activations with actual-shaped public tap facts, payment and required-number inputs progress without another announcement pause for cost bookkeeping");
        await host.StepAsync(); clock.Advance(TimeSpan.FromSeconds(2.39)); await host.StepAsync();
        check(provider.Commands.Count == 4, "The actual public cast after private cost inputs receives its own complete announcement beat");
        clock.Advance(TimeSpan.FromSeconds(.01)); await host.StepAsync();
        check(provider.Commands.LastOrDefault() is PassPriority { DecisionId: "cost-4" } && provider.Commands.Count == 5,
            "After the cast announcement the host submits a fresh current priority answer rather than an answer cached during the beat");

        foreach (ExecutionStep? tapStep in new ExecutionStep?[] { null, ExecutionStep.Resolution }) {
            var uncertainClock = new Clock();
            var uncertainPace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), uncertainClock);
            var uncertain = new CostProvider(tapStep);
            await using var uncertainHost = new AiTableHost(uncertain, _ => new CasualCommanderPolicy(), 42, pacing: uncertainPace);
            await uncertainHost.StepAsync(); uncertainClock.Advance(TimeSpan.FromSeconds(2.4)); await uncertainHost.StepAsync();
            await uncertainHost.StepAsync(); uncertainClock.Advance(TimeSpan.FromSeconds(2.39)); await uncertainHost.StepAsync();
            bool held = uncertain.Commands.Count == 1 && !uncertainPace.Ready("cost-cadence", 0);
            uncertainClock.Advance(TimeSpan.FromSeconds(.01)); await uncertainHost.StepAsync();
            check(held && uncertain.Commands is [UseOfferedAction, UseOfferedAction { ActionId: "mana-1" }]
                    && uncertainHost.LastFault == null,
                "A mana-source tap with " + (tapStep == null ? "missing" : "non-cost")
                    + " execution-step evidence retains its ordinary complete announcement beat");
        }
    }

    // Scripted authoritative observations/receipts, not a mana or Magic rules
    // model. The ordinary host, production policy and scoped commands run here.
    private sealed class CostProvider(ExecutionStep? tapStep = ExecutionStep.Cost, bool rolling = false) : IAutomatedSeatProvider
    {
        private int stage;
        internal List<GameCommand> Commands { get; } = [];
        internal Func<GameSnapshot, GameSnapshot>? Transform;
        private AutomatedSeatObservation Current()
        {
            string prompt = "cost-" + stage;
            var mana = Enumerable.Range(0, 2).Select(index => new Card {
                VisualId = "mana-source-" + index, Key = index == stage ? "mana-key-" + stage : "inactive-mana-key-" + stage + "-" + index,
                Name = "Producer", Type = "Land", Tapped = stage > index
            }).ToImmutableArray();
            var spell = new Card { VisualId = "spell", Key = "spell-key-" + stage, Name = "Spell", Type = "Sorcery" };
            var prior = new Card { VisualId = "prior", Name = "Prior public source", Type = "Artifact" };
            var executions = ImmutableArray.Create(
                new ExecutionOccurrence("prior", "prior", ExecutionKind.Trigger, ExecutionStep.Stack) { ActorPlayerId = 1, SourceCardId = "prior" },
                new ExecutionOccurrence("spell", "spell", ExecutionKind.Spell, stage == 4 ? ExecutionStep.Stack : stage == 3 ? ExecutionStep.Choice : ExecutionStep.Cost) {
                    ActorPlayerId = 0, SourceCardId = "spell" });
            foreach (int index in Enumerable.Range(0, Math.Min(stage, 2)))
                executions = executions.Add(new("mana-" + index, "spell", ExecutionKind.Mana, ExecutionStep.Complete) {
                    ActorPlayerId = 0, SourceCardId = "mana-source-" + index, ParentId = "spell", Outcome = ExecutionOutcome.Resolved });
            var stack = ImmutableArray.Create(new StackItem("Prior public source", "Prior ability", StackActionKind.TriggeredAbility, prior) {
                Id = "prior-stack", ExecutionId = "prior", ControllerId = 1 });
            var activity = ImmutableArray.Create(new ActivityEntry(1, 7, "MAIN1", "ability", 1, "Prior ability announced", "prior", null) {
                ExecutionId = "prior", ExecutionStep = ExecutionStep.Stack });
            if (rolling) activity = [new(0, 7, "MAIN1", "life", 1, "Old life receipt", null, null) { ExecutionId = "historic", ExecutionStep = ExecutionStep.Resolution },
                new(1, 7, "MAIN1", "life", 1, "Another old receipt", null, null), activity[0] with { Id = 2 }];
            // MatchActivity publishes the exact tap while paying each real
            // mana ability's cost. Its Mana occurrence completes immediately;
            // no ordinary cast/resolved activity is manufactured for it.
            foreach (int index in Enumerable.Range(0, Math.Min(stage, 2)))
                activity = activity.Add(new(index + (rolling ? 3 : 2), 7, "MAIN1", "tapped", 0, "Producer tapped.", "mana-source-" + index, "Producer") {
                    ExecutionId = tapStep == null ? "" : "mana-" + index, ExecutionStep = tapStep,
                    Change = new("state", "tapped", 0, 1), InterruptsQuietYield = false });
            if (stage == 4) {
                stack = stack.Insert(0, new("Spell", "Public cast", StackActionKind.Spell, spell) { Id = "spell-stack", ExecutionId = "spell", ControllerId = 0 });
                activity = activity.Add(new(rolling ? 5 : 4, 7, "MAIN1", "cast", 0, "Spell cast", "spell", null) { ExecutionId = "spell", ExecutionStep = ExecutionStep.Stack });
            }
            if (rolling) activity = activity.TakeLast(3).ToImmutableArray();
            DecisionPayload payload = stage switch {
                0 or 1 or 2 => new PaymentPayload(new("Pay", stage == 2), new("Cancel", true)),
                3 => new NumberPayload("1", new(1, 1)),
                _ => new PriorityPayload(new("Pass", true))
            };
            var state = new GameSnapshot("cost-cadence", "playing", null, null, 0, 7, "Main", "MAIN1", 0,
                [new(0, "Bot", 40, false, false, ImmutableDictionary<string, int>.Empty,
                    [new("Battlefield", 2, mana, null), new("Hand", stage == 4 ? 0 : 1, stage == 4 ? [] : [spell], null)]),
                 new(1, "Other player", 40, false, false, ImmutableDictionary<string, int>.Empty, [new("Battlefield", 1, [prior], null)])],
                stack, null, new(prompt, new(Source: new("spell")), payload) {
                    ExecutionId = stage < 4 ? "spell" : "", ExecutionStep = stage < 3 ? Mana.Contracts.ExecutionStep.Cost
                        : stage == 3 ? Mana.Contracts.ExecutionStep.Choice : null }) {
                    Revision = stage + 1, BoardRevision = stage + 1, DecisionOwnerId = 0, PriorityPlayerId = stage == 4 ? 0 : null,
                    StackActionVersion = Math.Min(stage + 1, 3), ResolutionChoiceVersion = stage < 3 ? 1 : 2,
                    Activity = activity, Executions = new(1, stage, executions, []) };
            var domain = payload is NumberPayload ? DecisionActionDomain.None : new DecisionActionDomain(stage + 1,
                ActionDomainCoverage.Complete, [], []);
            if (stage < 2) domain = domain with {
                Sources = [new(state.Id, prompt, mana[stage].Key, mana[stage].VisualId, [new("mana-" + stage, "activate", "Add green")])],
                Actions = [new("mana-" + stage, ActionEffectKind.Mana, [ActionEffectKind.Mana], [new(ActionCostKind.Tap, 1, true, "")], ActionAffordability.Payable) {
                    StableId = "producer-" + stage, ManaAbility = true, ManaAmount = 1, ManaColors = ["G"], PaymentManaColors = ["G"],
                    Production = new(SemanticKnowledge.Known, [new(ImmutableDictionary<string, int>.Empty.Add("G", 1))]) }] };
            if (rolling && stage == 0) state = state with { Executions = state.Executions! with {
                Occurrences = state.Executions.Occurrences.Add(new("historic", "historic", ExecutionKind.Spell, ExecutionStep.Complete) {
                    ActorPlayerId = 1, SourceCardId = "historical-source", Outcome = ExecutionOutcome.Resolved }) } };
            return new(0, state, domain, new() { UnpaidMana = stage < 2 ? ["{G}"] : [] });
        }
        public Task EnableAutomatedSeatsAsync(CancellationToken cancellation = default) { cancellation.ThrowIfCancellationRequested(); return Task.CompletedTask; }
        public Task<ImmutableArray<AutomatedSeatObservation>> ObserveAutomatedSeatsAsync(CancellationToken cancellation = default) {
            cancellation.ThrowIfCancellationRequested(); var current = Current();
            return Task.FromResult(ImmutableArray.Create(Transform == null ? current : current with { State = Transform(current.State) }));
        }
        public Task ExecuteAutomatedAsync(int seatId, GameCommand command, CancellationToken cancellation = default)
        {
            cancellation.ThrowIfCancellationRequested();
            var current = Current();
            if (seatId != 0 || command is not DecisionCommand answer || !new AiDecisionFrame(current.State, domain: current.Domain, semantics: current.Semantics).Allows(answer))
                throw new EngineCommandRejectedException("The scripted receipt requires this exact current input and offer.");
            Commands.Add(command); stage = Math.Min(4, stage + 1); return Task.CompletedTask;
        }
        public Task ReportAutomationFaultAsync(string gameId, int seatId, string reasonCode, CancellationToken cancellation = default) { cancellation.ThrowIfCancellationRequested(); throw new Exception("Unexpected cost cadence fault: " + reasonCode); }
    }
    private static async Task PaymentWithRollingHistory(Action<bool, string> check)
    {
        var clock = new Clock(); var pace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
        var provider = new CostProvider(rolling: true);
        await using var host = new AiTableHost(provider, _ => new CasualCommanderPolicy(), 42, pacing: pace);
        await host.StepAsync(); clock.Advance(TimeSpan.FromSeconds(2.4)); await host.StepAsync();
        await host.StepAsync(); await host.StepAsync(); await host.StepAsync();
        check(provider.Commands is [UseOfferedAction, UseOfferedAction, PayMana, ChooseNumber]
            && clock.Elapsed == TimeSpan.FromSeconds(2.4) && host.LastFault == null,
            "A rolling public activity window evicts old receipts without adding another2.4s pause between mana taps, payment or its required choice");
        await host.StepAsync();
        check(!pace.Ready("cost-cadence", 0), "A real new cast still receives its full announcement after rolling-history mana payment");
        var emptyClock = new Clock(); var emptyPace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), emptyClock);
        var empty = new CostProvider { Transform = state => state with { Stack = [], Activity = state.Activity.Where(item => item.Kind == "tapped")
            .Select(item => item with { Id = item.Id - 1 }).ToImmutableArray() } };
        await using (var emptyHost = new AiTableHost(empty, _ => new CasualCommanderPolicy(), 42, pacing: emptyPace)) {
            await emptyHost.StepAsync(); await emptyHost.StepAsync();
            check(empty.Commands.Count == 2 && emptyClock.Elapsed == TimeSpan.Zero,
                "An initially empty public feed accepts its first certified mana tap without inventing a gap or announcement");
        }
        foreach (string control in new[] { "effect", "gap", "skipped-events", "rewrite", "queued-source-change" }) {
            var guardedClock = new Clock(); var guardedPace = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), guardedClock);
            var guarded = new CostProvider(rolling: true);
            await using var guardedHost = new AiTableHost(guarded, _ => new CasualCommanderPolicy(), 42, pacing: guardedPace);
            await guardedHost.StepAsync(); guardedClock.Advance(TimeSpan.FromSeconds(2.4)); await guardedHost.StepAsync();
            guarded.Transform = state => control switch {
                "effect" => state with { Activity = state.Activity.Add(new(4, 7, "MAIN1", "life", 0, "Mana also changed life", null, null) {
                    ExecutionId = "mana-0", ExecutionStep = ExecutionStep.Resolution, Impact = new("life", -1, PlayerId: 0) }) },
                "gap" => state with { Activity = [state.Activity.Last()] },
                "skipped-events" => state with { Activity = state.Activity.SetItem(state.Activity.Length - 1, state.Activity.Last() with { Id = 5 }) },
                "rewrite" => state with { Activity = state.Activity.SetItem(0, state.Activity[0] with { ExecutionId = "prior", ExecutionStep = ExecutionStep.Stack }) },
                _ => state with { Executions = state.Executions! with {
                    Occurrences = state.Executions.Occurrences.Select(item => item.Id == "prior" ? item with { SourceCardId = "changed" } : item).ToImmutableArray() } }
            };
            await guardedHost.StepAsync();
            check(guarded.Commands.Count == 1 && !guardedPace.Ready("cost-cadence", 0),
                "Rolling-history mana acceleration retains the full announcement for " + control);
        }
    }
    private static async Task Pump(ClientSession session)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        do { session.Pump(); await Task.Delay(1); } while (session.Busy && DateTime.UtcNow < deadline);
        session.Pump(); if (session.Busy) throw new TimeoutException("The authored human priority receipt did not reconcile.");
    }

    private sealed class QueueProvider(int count) : IAutomatedSeatProvider
    {
        private readonly object gate = new();
        private int completed, responder;
        private long revision = 1;
        internal int Completed { get { lock (gate) return completed; } }
        internal int HumanCommands, BotCommands;
        internal List<GameCommand> Commands { get; } = [];
        internal List<string> BotDecisionIds { get; } = [];
        internal Func<GameSnapshot, GameSnapshot>? Transform;
        internal GameSnapshot View(int viewer)
        {
            lock (gate) {
                var source = new Card { Key = "current-source", VisualId = "source", CombatId = "source", Name = "Public trigger source", Type = "Artifact" };
                var occurrences = Enumerable.Range(0, count).Select(index => new ExecutionOccurrence("execution-" + index, "execution-" + index,
                    ExecutionKind.Trigger, index < completed ? ExecutionStep.Complete : ExecutionStep.Stack) {
                        ActorPlayerId = 0, SourceCardId = "source", Outcome = index < completed ? ExecutionOutcome.Resolved : null }).ToImmutableArray();
                var stack = Enumerable.Range(completed, count - completed).Select(index => new StackItem("Public trigger source", "Repeated public ability",
                    StackActionKind.TriggeredAbility, source) { Id = "stack-" + index, ExecutionId = "execution-" + index,
                        ControllerId = 0, Repetition = new("same-rules-source-targets", "source"), Targets = [new("player", "0", "Human0", 0)] }).ToImmutableArray();
                var activity = ImmutableArray.Create(new ActivityEntry(1, 7, "MAIN1", "ability", 0, "Group announced", "source", null) {
                    ExecutionId = "execution-0", ExecutionStep = ExecutionStep.Stack })
                    .AddRange(Enumerable.Range(0, completed).Select(index => new ActivityEntry(index + 2, 7, "MAIN1", "resolved", 0,
                        "Public trigger resolved", "source", null) { ExecutionId = "execution-" + index, ExecutionStep = ExecutionStep.Complete }));
                bool finished = completed == count;
                var state = new GameSnapshot("cadence-game", "playing", null, null, viewer, 7, "Main", "MAIN1", 0,
                    Enumerable.Range(0, 4).Select(seat => new Player(seat, seat < 2 ? "Human" : "AI", 40, seat == viewer, false,
                        ImmutableDictionary<string, int>.Empty, seat == 0 ? [new("Battlefield", 1, [source], null)] : [])).ToImmutableArray(), stack, null,
                    !finished && viewer == responder ? new("priority-" + completed + "-" + viewer + "-" + revision, new(), new PriorityPayload(new("Pass", true))) : null) {
                        Revision = revision, BoardRevision = revision, DecisionOwnerId = finished ? null : responder, PriorityPlayerId = finished ? null : responder,
                        ActionClass = finished ? "resolving" : "priority", StackInterruptionVersion = 1 + completed,
                        StackActionVersion = 1, ResolutionChoiceVersion = 1, Activity = activity,
                        Executions = new(1, completed, occurrences, occurrences.Take(completed).Select((item, index) => new ExecutionTransition(index + 1, item.Id,
                            ExecutionStep.Complete) { Outcome = ExecutionOutcome.Resolved }).ToImmutableArray()) };
                return Transform?.Invoke(state) ?? state;
            }
        }
        private Task Pass(int seat, GameCommand command)
        {
            lock (gate) {
                if (seat != responder || completed == count || command is not PassPriority || !GameCommandPermissions.Allows(View(seat), command))
                    throw new EngineCommandRejectedException("The authored provider requires its exact current responder and input.");
                Commands.Add(command);
                if (seat >= 2) { BotCommands++; BotDecisionIds.Add(((PassPriority)command).DecisionId); } else HumanCommands++;
                revision++; if (++responder == 4) { responder = 0; completed++; }
                return Task.CompletedTask;
            }
        }
        internal Task PassHuman(int seat) => Pass(seat, new PassPriority(View(seat).Id, View(seat).Decision!.Id));
        internal IMatchConnection Human(int seat) => new HumanConnection(this, seat);
        public Task EnableAutomatedSeatsAsync(CancellationToken cancellation = default) { cancellation.ThrowIfCancellationRequested(); return Task.CompletedTask; }
        public Task<ImmutableArray<AutomatedSeatObservation>> ObserveAutomatedSeatsAsync(CancellationToken cancellation = default)
        {
            cancellation.ThrowIfCancellationRequested();
            return Task.FromResult(Enumerable.Range(2, 2).Select(seat => {
                var state = View(seat);
                return new AutomatedSeatObservation(seat, state, state.Decision == null ? DecisionActionDomain.None
                    : new(state.Revision, ActionDomainCoverage.Complete, [], []), new());
            }).ToImmutableArray());
        }
        public Task ExecuteAutomatedAsync(int seatId, GameCommand command, CancellationToken cancellation = default) { cancellation.ThrowIfCancellationRequested(); return Pass(seatId, command); }
        public Task ReportAutomationFaultAsync(string gameId, int seatId, string reasonCode, CancellationToken cancellation = default) { cancellation.ThrowIfCancellationRequested(); throw new Exception("Unexpected authored bot fault: " + reasonCode); }
        private sealed class HumanConnection(QueueProvider owner, int seat) : IMatchConnection
        {
            public Task<GameSnapshot?> ObserveAsync() => Task.FromResult<GameSnapshot?>(owner.View(seat));
            public Task ExecuteAsync(GameCommand command) => owner.Pass(seat, command);
            public Task ConcedeAsync(string gameId) => throw new InvalidOperationException("The cadence fixture never concedes.");
        }
    }
}
