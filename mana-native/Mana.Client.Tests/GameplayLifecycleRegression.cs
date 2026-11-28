using System.Collections.Immutable;
using Mana.AI;
using Mana.Client;
using Mana.Contracts;
using Mana.Runtime;

// Provider faults, not simulated card resolution. The same failures cross both
// public adapters; separate packaged-engine journeys establish real rules progress.
internal static class GameplayLifecycleRegression
{
    private static readonly TimeSpan Guard = TimeSpan.FromSeconds(5);
    internal static async Task RunAsync(Action<bool, string> check)
    {
        await Completion(check);
        await PartialBatch(check);
        await LateRead(check);
        foreach (bool cancel in new[] { false, true }) await BlockingCancellation(cancel, check);
        foreach (string mode in new[] { "rejected", "unknown", "dispatch-timeout", "read-timeout", "foreign", "malformed" }) {
            await Human(mode, check);
            await Automated(mode, check);
        }
    }

    private static GameSnapshot State() => new("lifecycle-game", "playing", null, null, 0, 1, "Pregame", "PREGAME", 0,
        [new(0, "Owner", 40, true, false, ImmutableDictionary<string, int>.Empty, [])], [], null,
        new("opening", new(), new OpeningHandPayload(new("Keep", true), new("Mulligan", true)))) { Revision = 1, BoardRevision = 1 };
    private static KeepOpeningHand Command() => new(State().Id, State().Decision!.Id);

    private static async Task Completion(Action<bool, string> check)
    {
        var exchange = new GameplayExchange(new(1, State().Id, 0));
        bool premature = false;
        try { exchange.Publish(true); } catch (InvalidOperationException) { premature = true; }
        check(premature && exchange.Phase == GameplayPhase.Admitted, "An admitted operation cannot claim completion before validated readback");
        await exchange.ExecuteAsync(Command(), _ => Task.CompletedTask);
        check(exchange.CommandAcknowledged && exchange.Phase == GameplayPhase.AwaitingObservation,
            "A transport acknowledgement retains an observation obligation rather than claiming rules resolution");
        await exchange.ObserveAsync(_ => Task.FromResult<GameSnapshot?>(State()));
        check(exchange.Publish(true) && !exchange.Publish(true) && exchange.Phase == GameplayPhase.Published,
            "One validated handoff publishes exactly once even when completion is requested twice");
        bool reopened = false;
        try { await exchange.ObserveAsync(_ => Task.FromResult<GameSnapshot?>(State())); } catch (InvalidOperationException) { reopened = true; }
        exchange.Retire();
        check(reopened && exchange.Phase == GameplayPhase.Published, "A completed operation cannot reopen readback or lose its publication receipt");

        var foreign = new GameplayExchange(new(2, "other-game", 0)); int calls = 0;
        try { await foreign.ExecuteAsync(Command(), _ => { calls++; return Task.CompletedTask; }); } catch (EngineCommandRejectedException) { }
        check(calls == 0 && foreign.Failure?.Phase == GameplayFailurePhase.DispatchRejected,
            "Foreign-game dispatch is rejected before reaching the provider");
    }

    private static async Task PartialBatch(Action<bool, string> check)
    {
        var exchange = new GameplayExchange(new(3, State().Id, 0));
        await exchange.ExecuteAsync(Command(), _ => Task.CompletedTask);
        await exchange.ObserveAsync(_ => Task.FromResult<GameSnapshot?>(State()));
        try { await exchange.ExecuteAsync(Command(), _ => throw new EngineCommandRejectedException("second command refused")); } catch (EngineCommandRejectedException) { }
        check(exchange.CommandAcknowledged && exchange.Failure?.Phase == GameplayFailurePhase.DispatchUnknown,
            "A later known rejection cannot erase an earlier acknowledged command in the same operation");
        try { await exchange.ObserveAsync(_ => throw new IOException("readback lost")); } catch (IOException) { }
        check(exchange.Failure?.Phase == GameplayFailurePhase.ReadbackUnknown,
            "Read failure retains application uncertainty after a partially acknowledged batch");
        exchange.Retire();
    }

    private static async Task LateRead(Action<bool, string> check)
    {
        var exchange = new GameplayExchange(new(4, State().Id, 0));
        var reply = new TaskCompletionSource<GameSnapshot?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var read = exchange.ObserveAsync(_ => { entered.TrySetResult(); return reply.Task; });
        await entered.Task.WaitAsync(Guard); exchange.Retire(); var returned = State(); reply.SetResult(returned);
        check(ReferenceEquals(await read.WaitAsync(Guard), returned) && !exchange.Publish(true) && exchange.Phase == GameplayPhase.Retired,
            "A late observation remains available for discard diagnostics without resurrecting retired ownership");
    }

    private static async Task BlockingCancellation(bool cancel, Action<bool, string> check)
    {
        var clock = new Clock(); using var owner = new CancellationTokenSource();
        using var release = new ManualResetEventSlim();
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var callback = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var reply = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var work = ProviderWork.RunAsync(token => {
            token.Register(() => { callback.TrySetResult(); release.Wait(); finished.TrySetResult(); });
            entered.TrySetResult(); return reply.Task;
        }, GameplayExchange.ProviderLimit, clock, owner.Token);
        try {
            await entered.Task.WaitAsync(Guard); await Until(() => clock.Pending > 0);
            if (cancel) owner.Cancel(); else clock.Advance(45);
            Exception? error = null;
            try { await work.WaitAsync(Guard); } catch (Exception failure) { error = failure; }
            await callback.Task.WaitAsync(Guard);
            check((cancel ? error is OperationCanceledException : error is TimeoutException) && !finished.Task.IsCompleted,
                "A blocking provider cancellation callback cannot retain the owner's " + (cancel ? "canceled wait" : "deadline"));
        } finally { release.Set(); reply.TrySetException(new IOException("late provider fault")); await finished.Task.WaitAsync(Guard); }
    }

    private static async Task Human(string mode, Action<bool, string> check)
    {
        var clock = new Clock(); var port = new Port(mode); var session = new ClientSession(port, clock: clock);
        session.Accept(State());
        try {
            check(session.Submit(Command()), "Human operation enters its current scoped decision: " + mode);
            if (mode == "dispatch-timeout") {
                await port.DispatchEntered.Task.WaitAsync(Guard); await Until(() => clock.Pending > 0); clock.Advance(45);
            } else if (mode == "read-timeout") {
                await port.ReadEntered.Task.WaitAsync(Guard); await Until(() => clock.Pending > 0); clock.Advance(45);
            }
            await Until(() => !session.Busy, session.Pump);
            check(port.Commands == 1 && (mode == "rejected" ? !session.NeedsRecovery
                    : session.UncertainCommand && session.NeedsRecovery),
                "Human adapter preserves one dispatch and the correct rejection/uncertainty outcome: " + mode);
            if (mode != "rejected") check(!session.Submit(Command()) && port.Commands == 1,
                "Human recovery cannot replay the uncertain command: " + mode);
        } finally { session.Close(); port.Release.TrySetResult(); }
    }

    private static async Task Automated(string mode, Action<bool, string> check)
    {
        var clock = new Clock(); var port = new Port(mode); var policy = new Policy();
        await using var host = new AiTableHost(port, _ => policy, 42, operationClock: clock);
        try {
            var first = host.StepAsync();
            if (mode == "dispatch-timeout") {
                await port.DispatchEntered.Task.WaitAsync(Guard); await Until(() => clock.Pending > 0); clock.Advance(45);
            }
            await first.WaitAsync(Guard);
            if (mode is "read-timeout" or "foreign" or "malformed") {
                var read = host.StepAsync();
                if (mode == "read-timeout") {
                    await port.ReadEntered.Task.WaitAsync(Guard); await Until(() => clock.Pending > 0); clock.Advance(45);
                }
                bool refused = false;
                try { await read.WaitAsync(Guard); } catch (Exception error) when (error is TimeoutException or IOException or ArgumentException) { refused = true; }
                check(refused, "AI adapter rejects failed or invalid readback before policy evaluation: " + mode);
            }
            check(port.Commands == 1 && policy.Calls == 1 && (mode is "unknown" or "dispatch-timeout"
                    ? host.LastFault?.ReasonCode == "execution-unknown" : host.LastFault == null),
                "AI adapter retains one dispatch without evaluating or replaying late/unknown work: " + mode);
        } finally { port.Release.TrySetResult(); }
    }

    private static async Task Until(Func<bool> done, Action? pump = null)
    {
        using var deadline = new CancellationTokenSource(Guard);
        while (!done()) { pump?.Invoke(); await Task.Delay(1, deadline.Token); }
        pump?.Invoke();
    }
    private sealed class Policy : IAiPolicy
    {
        internal int Calls;
        public AiPolicyDescriptor Descriptor { get; } = new("lifecycle-test.v1", AiTasks.All);
        public Task<AiProposal> EvaluateAsync(AiDecisionRequest request, CancellationToken cancellation)
        { Calls++; return Task.FromResult<AiProposal>(new AiProposal.Answer(Command(), "current")); }
    }
    private sealed class Port(string mode) : IMatchConnection, IAutomatedSeatProvider
    {
        internal int Commands;
        internal readonly TaskCompletionSource DispatchEntered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource ReadEntered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource Release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task ExecuteAsync(GameCommand command) => Dispatch();
        public Task ExecuteAutomatedAsync(int seatId, GameCommand command, CancellationToken cancellation = default) => Dispatch();
        private Task Dispatch() {
            Interlocked.Increment(ref Commands); DispatchEntered.TrySetResult();
            return mode switch {
                "rejected" => Task.FromException(new EngineCommandRejectedException("refused before dispatch")),
                "unknown" => Task.FromException(new IOException("reply lost")),
                "dispatch-timeout" => Release.Task,
                _ => Task.CompletedTask
            };
        }
        private async Task<GameSnapshot> Read() {
            if (Commands == 0) return State();
            ReadEntered.TrySetResult();
            if (mode == "read-timeout") await Release.Task;
            return mode switch {
                "foreign" => State() with { ViewerId = 9 },
                "malformed" => State() with { Executions = new(5, 1, [], []) },
                _ => State()
            };
        }
        public async Task<GameSnapshot?> ObserveAsync() => await Read();
        public async Task<ImmutableArray<AutomatedSeatObservation>> ObserveAutomatedSeatsAsync(CancellationToken cancellation = default)
            => [new(0, await Read(), DecisionActionDomain.None, new())];
        public Task EnableAutomatedSeatsAsync(CancellationToken cancellation = default) => Task.CompletedTask;
        public Task ReportAutomationFaultAsync(string gameId, int seatId, string reasonCode, CancellationToken cancellation = default) => Task.CompletedTask;
        public Task ConcedeAsync(string gameId) => throw new InvalidOperationException("No lifecycle recovery concedes");
    }
    private sealed class Clock : TimeProvider
    {
        private readonly object gate = new(); private long ticks; private readonly List<Timer> timers = [];
        internal int Pending { get { lock (gate) return timers.Count(timer => timer.Due != long.MaxValue); } }
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() { lock (gate) return ticks; }
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
        internal void Advance(int seconds) {
            Timer[] due;
            lock (gate) { ticks += TimeSpan.FromSeconds(seconds).Ticks; due = timers.Where(timer => timer.Due <= ticks).ToArray(); foreach (var timer in due) timer.Due = long.MaxValue; }
            foreach (var timer in due) timer.Fire();
        }
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period) => new Timer(this, callback, state, dueTime);
        private sealed class Timer : ITimer
        {
            private readonly Clock owner; private readonly TimerCallback callback; private readonly object? state;
            internal long Due;
            internal Timer(Clock owner, TimerCallback callback, object? state, TimeSpan due) { this.owner = owner; this.callback = callback; this.state = state; lock (owner.gate) { owner.timers.Add(this); Change(due, Timeout.InfiniteTimeSpan); } }
            internal void Fire() => callback(state);
            public bool Change(TimeSpan dueTime, TimeSpan period) { lock (owner.gate) Due = dueTime == Timeout.InfiniteTimeSpan ? long.MaxValue : owner.ticks + dueTime.Ticks; return true; }
            public void Dispose() { lock (owner.gate) owner.timers.Remove(this); }
            public ValueTask DisposeAsync() { Dispose(); return ValueTask.CompletedTask; }
        }
    }
}
