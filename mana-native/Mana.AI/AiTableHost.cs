using System.Collections.Immutable;
using Mana.Contracts;
using Mana.Runtime;

namespace Mana.AI;

public sealed record AiHostFault(string GameId, int SeatId, string ReasonCode)
{
    public AiFailure? Failure { get; init; }
}

/// <summary>Host-only failure evidence. Never part of a policy's seat knowledge or public match state.</summary>
public interface IAiHostDiagnostics
{
    void Report(AiHostFault fault, Exception? error);
}

/// <summary>
/// Composition-owned driver. Only this host sees the private bot port; policies
/// receive immutable individual-seat frames and submit through ordinary rules
/// inputs. There is no legacy strategy or automatic concession fallback.
/// </summary>
public sealed partial class AiTableHost(IAutomatedSeatProvider provider, Func<int, IAiPolicy> policy,
    long seed, AiSeatLimits? limits = null, IAiHostDiagnostics? diagnostics = null, IAiHostPacing? pacing = null,
    TimeProvider? operationClock = null) : IAsyncDisposable
{
    private static readonly TimeSpan ProviderTimeout = TimeSpan.FromSeconds(45);
    private static readonly TimeSpan ObservationTimeout = TimeSpan.FromSeconds(45);
    private readonly TimeProvider operationTime = operationClock ?? TimeProvider.System;
    private readonly SemaphoreSlim step = new(1);
    private readonly SemaphoreSlim startup = new(1);
    private readonly Dictionary<(string Game, int Seat), AiSeatSession> seats = [];
    private readonly CancellationTokenSource lifetime = new();
    private readonly HashSet<string> faultedGames = [];
    private readonly Dictionary<(string Game, int Seat), AiDecisionStamp> rejected = [];
    private long exchangeGeneration;
    private sealed record AwaitingObservation(long Started, AiFailure Evidence, GameplayExchange Exchange, GameSnapshot Previous);
    private readonly Dictionary<(string Game, int Seat), AwaitingObservation> awaitingObservation = [];
    private readonly Dictionary<(string Game, int Seat), (long Revision, long Board)> publicReadProgress = [];
    private readonly Dictionary<string, ImmutableHashSet<int>> publicReadRosters = [];
    private readonly Dictionary<string, ImmutableHashSet<int>> publicReadOwners = [];
    private readonly HashSet<string> publicReadBaselines = [];
    private Task? runner;
    private bool enabled, disposed;
    public AiHostFault? LastFault { get; private set; }
    public ImmutableArray<AiSeatHistory> Histories {
        get { lock (seats) return seats.Values.Select(seat => seat.History).ToImmutableArray(); }
    }

    public async Task StartAsync(CancellationToken cancellation = default)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        using var stopping = CancellationTokenSource.CreateLinkedTokenSource(cancellation, lifetime.Token);
        var token = stopping.Token;
        await startup.WaitAsync(token).ConfigureAwait(false);
        try {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (enabled && runner is { IsCompleted: false }) return;
            await AwaitProvider("enable", provider.EnableAutomatedSeatsAsync, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            enabled = true;
            LastFault = null;
            runner = Task.Run(RunAsync);
        } finally { startup.Release(); }
    }

    // Also used by deterministic integration runners: one fresh observation,
    // at most one scoped command per seat, with an explicit engine receipt.
    public async Task StepAsync(CancellationToken cancellation = default)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        await StepCoreAsync(cancellation).ConfigureAwait(false);
    }

    // Acknowledgement or new privately owned public progress requests another read,
    // never input consumption or permission to reuse this batch. Unchanged
    // work keeps the idle backoff.
    private enum AiHostStepOutcome { WaitForCurrentWork, ReobserveCurrentWork }

    private async Task<AiHostStepOutcome> StepCoreAsync(CancellationToken cancellation)
    {
        using var stopping = CancellationTokenSource.CreateLinkedTokenSource(cancellation, lifetime.Token);
        var token = stopping.Token;
        await step.WaitAsync(token).ConfigureAwait(false);
        bool acceptedSubmission = false, acceptedControl = false, backoffRequired = false;
        try {
            ImmutableArray<AutomatedSeatObservation> observed;
            try { observed = await AwaitProvider("observe", provider.ObserveAutomatedSeatsAsync, token).ConfigureAwait(false); }
            catch (EngineObservationSupersededException) {
                // Discovery produced no authority. The next ordinary host step
                // must obtain a new complete batch before evaluating any seat.
                // Other provider failures still reach the diagnostic/fault path.
                await CheckSupersededProgressAsync(token).ConfigureAwait(false);
                return AiHostStepOutcome.WaitForCurrentWork;
            }
            supersededSince = null;
            // Admit the whole audience batch before it changes pacing, policy,
            // progress watches, or any accepted-command lifecycle.
            foreach (var item in observed) {
                GameplayObservation.ValidateAudience(item.State, item.State.Id, item.SeatId);
                if (awaitingObservation.TryGetValue((item.State.Id, item.SeatId), out var pending))
                    GameplayObservation.Validate(pending.Previous, item.State);
                else GameplayObservation.Validate(null, item.State);
            }
            foreach (var item in observed)
                if (awaitingObservation.TryGetValue((item.State.Id, item.SeatId), out var pending)) {
                    pending.Exchange.Observe(item.State, pending.Previous);
                    if (item.State.Revision >= pending.Previous.Revision)
                        awaitingObservation[(item.State.Id, item.SeatId)] = pending with { Previous = item.State };
                }
            pacing?.Observe(observed.Select(item => AiTableProgress.From(item.State)).ToImmutableArray());
            if (await CheckMatchProgressAsync(observed, token).ConfigureAwait(false)) return AiHostStepOutcome.ReobserveCurrentWork;
            var active = observed.Select(item => (item.State.Id, item.SeatId)).ToHashSet();
            await RetirePriorityOwnersAsync(active, token).ConfigureAwait(false);
            faultedGames.RemoveWhere(game => !active.Any(key => key.Id == game));
            lock (seats) {
                foreach (var key in seats.Keys.Where(key => !active.Contains(key)).ToArray()) {
                    seats[key].Dispose(); seats.Remove(key);
                    rejected.Remove(key);
                    FinishObservation(key, false);
                }
            }
            bool newOwnedBoard = ObserveOwnedPublicProgress(observed, active);
            bool progressFramesValid = true;
            foreach (var item in observed) {
                token.ThrowIfCancellationRequested();
                var state = item.State;
                if (state.ViewerId != item.SeatId) throw new InvalidDataException("The automated observation belongs to another seat.");
                if (faultedGames.Contains(state.Id)) { backoffRequired = true; continue; }
                var key = (state.Id, item.SeatId);
                AiSeatSession session;
                try {
                    lock (seats) {
                        if (!seats.TryGetValue(key, out session!)) {
                            session = new(state.Id, item.SeatId, policy(item.SeatId), seed,
                                // A causal declaration can span hundreds of
                                // acknowledged card assignments and pipe trips.
                                limits ?? new(TimeSpan.FromSeconds(30), 4096));
                            seats.Add(key, session);
                        }
                    }
                } catch (Exception error) {
                    await FaultAsync(state.Id, item.SeatId, "policy-configuration", token, error).ConfigureAwait(false);
                    backoffRequired = true;
                    continue;
                }
                // Execution/resource facts matter even between owned inputs;
                // their validation precedes observation-owner mutation.
                if (!session.ObserveAutomaticProgress(state)) {
                    progressFramesValid = false;
                    if (await CheckObservationProgress(key, token).ConfigureAwait(false)) backoffRequired = true;
                    continue;
                }
                PriorityWork priorityWork;
                // No private prompt retires this accepted-command scope. The
                // shared progress watch owns the ensuing automatic-work wait,
                // including when priority metadata reserves this iteration.
                if (state.Decision == null) FinishObservation(key, true);
                try { priorityWork = await MaintainPriorityAsync(item, session, token).ConfigureAwait(false); }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
                catch (Exception error) {
                    await FaultAsync(state.Id, item.SeatId, error is PriorityEvidenceOverflowException
                        ? "priority-observation-overflow" : "priority-control-unknown", token, error).ConfigureAwait(false);
                    backoffRequired = true; continue;
                }
                acceptedControl |= priorityWork == PriorityWork.Refreshed;
                if (priorityWork != PriorityWork.Policy) {
                    session.Observe(null); continue;
                }
                if (state.Status != "playing" || state.Decision == null || state.Viewer?.Eliminated != false) {
                    FinishObservation(key, true);
                    session.Observe(null); continue;
                }
                AiDecisionFrame? frame = null;
                // Only a valid newly admitted authority retires an accepted
                // command's wait. Identical successful polls and presentation
                // pauses cannot continually grant another waiting allowance.
                if (awaitingObservation.ContainsKey(key)) {
                    frame = new(state, domain: item.Domain, semantics: item.Semantics);
                    if (session.Observe(frame)) FinishObservation(key, true);
                    if (await CheckObservationProgress(key, token).ConfigureAwait(false)) { backoffRequired = true; continue; }
                }
                // A presentation pause never caches an answer.
                // Skip this iteration and re-observe current authority next time.
                if (pacing != null && !pacing.Ready(state.Id, item.SeatId)) continue;
                frame ??= new(state, domain: item.Domain, semantics: item.Semantics);
                if (rejected.Remove(key, out var priorRejection) && priorRejection == frame.Stamp) {
                    await FaultAsync(state.Id, item.SeatId, "rejected-command", token).ConfigureAwait(false);
                    backoffRequired = true;
                    continue;
                }
                session.Observe(frame);
                var result = await session.EvaluateAsync(token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                if (result.Status is AiSeatStatus.Unavailable or AiSeatStatus.Invalid or AiSeatStatus.BudgetExceeded or AiSeatStatus.NeedsRecovery) {
                    await FaultAsync(state.Id, item.SeatId, result.Status.ToString().ToLowerInvariant(), token,
                        failure: result.Failure).ConfigureAwait(false);
                    backoffRequired = true;
                    continue;
                }
                if (session.TakeCommand() is not { } ticket) continue;
                var exchange = new GameplayExchange(new(++exchangeGeneration, state.Id, item.SeatId), operationTime);
                try {
                    await exchange.ExecuteAsync(ticket.Command, stop => provider.ExecuteAutomatedAsync(item.SeatId, ticket.Command, stop), token).ConfigureAwait(false);
                    acceptedSubmission |= session.Report(ticket, AiExecutionReceipt.Accepted);
                    awaitingObservation[key] = new(operationTime.GetTimestamp(),
                        ticket.FailureEvidence(AiFailureKind.ObservationNoProgress, "accepted-no-progress"), exchange, state);
                } catch (EngineCommandRejectedException) {
                    exchange.Retire();
                    session.Report(ticket, AiExecutionReceipt.Rejected);
                    rejected[key] = ticket.Stamp;
                    backoffRequired = true;
                    // The engine may have advanced between observation and reply.
                    // The next iteration must observe a new scope, never replay.
                } catch (OperationCanceledException) when (token.IsCancellationRequested) {
                    exchange.Retire();
                    // Cancellation stops waiting. A dispatched command may still
                    // finish; neither acceptance nor a safe retry is inferred.
                    session.Report(ticket, AiExecutionReceipt.Unknown);
                    throw;
                } catch (Exception error) {
                    exchange.Retire();
                    session.Report(ticket, AiExecutionReceipt.Unknown);
                    await FaultAsync(state.Id, item.SeatId, "execution-unknown", token, error, session.View.Failure).ConfigureAwait(false);
                    backoffRequired = true;
                }
            }
            // A pacing owner can close while this step awaits provider work.
            // Recheck only the new scheduling hint; existing post-ACK refresh
            // semantics remain independent and cannot grant an input answer.
            bool freshPublicWork = newOwnedBoard && progressFramesValid && (pacing == null
                || observed.Where(row => row.State.Viewer is { Eliminated: false })
                    .All(row => pacing.Ready(row.State.Id, row.SeatId)));
            return (acceptedSubmission || acceptedControl || freshPublicWork) && !backoffRequired
                ? AiHostStepOutcome.ReobserveCurrentWork
                : AiHostStepOutcome.WaitForCurrentWork;
        } finally { step.Release(); }
    }

    // A new public board in an already-bound privately owned scope is continuing
    // rules work, not an idle poll. This requests one independent provider read;
    // it supplies no decision, pacing credit, command or renewed work budget.
    private bool ObserveOwnedPublicProgress(ImmutableArray<AutomatedSeatObservation> observed,
        HashSet<(string Id, int SeatId)> active)
    {
        var games = active.Select(key => key.Id).ToHashSet();
        // Missing live views revoke command sessions above, but cannot erase
        // read-progress ceilings or the certificate of who is privately owned.
        foreach (var key in publicReadProgress.Keys.Where(key => !games.Contains(key.Game)).ToArray()) publicReadProgress.Remove(key);
        foreach (string game in publicReadRosters.Keys.Where(game => !games.Contains(game)).ToArray()) publicReadRosters.Remove(game);
        foreach (string game in publicReadOwners.Keys.Where(game => !games.Contains(game)).ToArray()) publicReadOwners.Remove(game);
        publicReadBaselines.RemoveWhere(game => !games.Contains(game));
        bool fresh = false;
        foreach (var group in observed.GroupBy(row => row.State.Id)) {
            var rows = group.ToArray();
            if (rows.Any(row => row.State.ViewerId != row.SeatId || row.State.Viewer == null
                    || row.State.Status is not ("playing" or "resolving") || row.State.Error != null
                    || row.State.Revision < 0 || row.State.BoardRevision < 0)) {
                publicReadBaselines.Add(group.Key);
                continue;
            }
            var players = rows[0].State.Players;
            var ids = players.Select(player => player.Id).ToImmutableHashSet();
            bool coherent = ids.Count == players.Length && ids.All(id => id >= 0)
                && rows.Select(row => row.SeatId).Distinct().Count() == rows.Length
                && rows.All(row => row.State.Players.Length == ids.Count
                    && row.State.Players.Select(player => player.Id).ToHashSet().SetEquals(ids)
                    && row.State.Players.All(player => players.Single(original => original.Id == player.Id).Eliminated == player.Eliminated));
            bool rosterKnown = publicReadRosters.TryGetValue(group.Key, out var roster);
            if (!rosterKnown && coherent) publicReadRosters.Add(group.Key, roster = ids);
            if (!coherent || rosterKnown && !roster!.SetEquals(ids)) {
                publicReadBaselines.Add(group.Key);
                continue;
            }
            var living = players.Where(player => !player.Eliminated).Select(player => player.Id).ToHashSet();
            var owned = rows.Select(row => row.SeatId).ToImmutableHashSet();
            publicReadOwners.TryGetValue(group.Key, out var knownOwners);
            knownOwners ??= [];
            if (!owned.IsSubsetOf(knownOwners)) publicReadBaselines.Add(group.Key);
            knownOwners = knownOwners.Union(owned);
            publicReadOwners[group.Key] = knownOwners;
            bool complete = knownOwners.Where(living.Contains).All(owned.Contains);
            if (!complete) publicReadBaselines.Add(group.Key);
            bool bound = rosterKnown && coherent && roster!.SetEquals(ids);
            bool advanced = false, monotonic = true;
            foreach (var row in rows) {
                var key = (group.Key, row.SeatId);
                bool priorKnown = publicReadProgress.TryGetValue(key, out var prior);
                bound &= priorKnown && seats.ContainsKey(key);
                bool ordered = !priorKnown || row.State.Revision >= prior.Revision && row.State.BoardRevision >= prior.Board;
                monotonic &= ordered;
                advanced |= priorKnown && living.Contains(row.SeatId) && row.State.BoardRevision > prior.Board;
                if (ordered) publicReadProgress[key] = (row.State.Revision, row.State.BoardRevision);
            }
            if (!monotonic) publicReadBaselines.Add(group.Key);
            bool baseline = complete && monotonic && publicReadBaselines.Remove(group.Key);
            if (!baseline && complete && bound && monotonic && advanced && living.Count >= 2 && living.Overlaps(owned)
                && rows.Where(row => living.Contains(row.SeatId)).All(row => pacing == null || pacing.Ready(group.Key, row.SeatId)))
                fresh = true;
        }
        return fresh;
    }

    private async Task<bool> CheckObservationProgress((string Game, int Seat) key, CancellationToken cancellation)
    {
        if (!awaitingObservation.TryGetValue(key, out var awaiting)
            || operationTime.GetElapsedTime(awaiting.Started) < ObservationTimeout) return false;
        FinishObservation(key, false);
        await FaultAsync(key.Game, key.Seat, "accepted-no-progress", cancellation,
            new TimeoutException("The automated decision did not advance after an accepted command."), awaiting.Evidence).ConfigureAwait(false);
        return true;
    }

    private void FinishObservation((string Game, int Seat) key, bool published)
    {
        if (!awaitingObservation.Remove(key, out var pending)) return;
        if (published) pending.Exchange.Publish(true); else pending.Exchange.Retire();
    }

    private async Task FaultAsync(string game, int seat, string reason, CancellationToken cancellation,
        Exception? error = null, AiFailure? failure = null)
    {
        LastFault = new(game, seat, reason) { Failure = failure };
        ReportDiagnostic(LastFault, error);
        faultedGames.Add(game);
        foreach (var key in awaitingObservation.Keys.Where(key => key.Game == game).ToArray()) FinishObservation(key, false);
        try { await WithdrawPriorityGameAsync(game, cancellation).ConfigureAwait(false); }
        catch (Exception withdrawal) { ReportDiagnostic(new(game, seat, "priority-withdrawal-unknown"), withdrawal); }
        await AwaitProvider("fault-report", stop => provider.ReportAutomationFaultAsync(game, seat, reason, stop), cancellation).ConfigureAwait(false);
    }

    private Task AwaitProvider(string operation, Func<CancellationToken, Task> begin, CancellationToken cancellation)
        => AwaitProvider(operation, async stop => { await begin(stop).ConfigureAwait(false); return true; }, cancellation);

    private async Task<T> AwaitProvider<T>(string operation, Func<CancellationToken, Task<T>> begin, CancellationToken cancellation)
    {
        try { return await ProviderWork.RunAsync(begin, ProviderTimeout, operationTime, cancellation).ConfigureAwait(false); }
        catch (TimeoutException error) {
            throw new TimeoutException("The automated provider did not complete its " + operation + " operation in time.", error);
        }
    }

    private void ReportDiagnostic(AiHostFault fault, Exception? error)
    {
        try { diagnostics?.Report(fault, error); }
        catch { /* Failed evidence storage cannot change the fail-closed match outcome. */ }
    }

    private async Task RunAsync()
    {
        try {
            while (!lifetime.IsCancellationRequested) {
                // This private loop's lifetime is authoritative during normal
                // disposal; public StepAsync retains its strict disposed check.
                var outcome = await StepCoreAsync(lifetime.Token).ConfigureAwait(false);
                if (outcome == AiHostStepOutcome.WaitForCurrentWork)
                    await Task.Delay(TimeSpan.FromMilliseconds(40), operationTime, lifetime.Token).ConfigureAwait(false);
            }
        } catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
        catch (Exception error) {
            // A failed private connection is not a legal pass. Revoke all work;
            // the owning engine connection reports its failure to the table.
            LastFault ??= new("", -1, "provider-failed");
            (string Game, int Seat)[] owned;
            lock (seats) { owned = seats.Keys.ToArray(); foreach (var seat in seats.Values) seat.Dispose(); }
            // The failing batch may belong to any seat. Do not misidentify the
            // first previously owned seat as the source of a provider failure.
            ReportDiagnostic(new("", -1, "provider-failed"), error);
            foreach (var game in owned.GroupBy(key => key.Game)) {
                var seat = game.First();
                // A fault-report timeout is not permission to repeat that report.
                if (faultedGames.Contains(seat.Game)) continue;
                try { await FaultAsync(seat.Game, seat.Seat, "provider-failed", lifetime.Token).ConfigureAwait(false); }
                catch { /* The disconnected engine owns connection-failure presentation. */ }
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (disposed) return;
        disposed = true; lifetime.Cancel();
        await startup.WaitAsync().ConfigureAwait(false);
        try {
            if (runner != null) await runner.ConfigureAwait(false);
            await step.WaitAsync().ConfigureAwait(false);
            try {
                using var cleanup = new CancellationTokenSource(TimeSpan.FromSeconds(5), operationTime);
                try { await WithdrawPriorityGameAsync(null, cleanup.Token).ConfigureAwait(false); }
                finally {
                    // A failed negative receipt leaves server consent uncertain,
                    // but it cannot retain local policy work or reusable tickets.
                    lock (seats) { foreach (var seat in seats.Values) seat.Dispose(); seats.Clear(); }
                    foreach (var key in awaitingObservation.Keys.ToArray()) FinishObservation(key, false);
                    publicReadProgress.Clear(); publicReadRosters.Clear();
                    publicReadOwners.Clear(); publicReadBaselines.Clear();
                }
            }
            finally { step.Release(); }
        } finally { startup.Release(); lifetime.Dispose(); }
    }
}
