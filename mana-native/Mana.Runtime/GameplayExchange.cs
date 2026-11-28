using Mana.Contracts;

namespace Mana.Runtime;

public sealed record GameplayOwner(long Generation, string? GameId, int? SeatId);
public enum GameplayPhase { Admitted, Dispatching, AwaitingObservation, Observing, AwaitingPublication, Published, Retired }
public enum GameplayFailurePhase { DispatchRejected, DispatchUnknown, Observation, ReadbackUnknown }
public sealed record GameplayFailure(GameplayFailurePhase Phase, GameplayOwner Owner, Exception Cause);

/// <summary>One owned exchange, including multi-command continuations. A wire
/// acknowledgement is retained separately from observation and publication.
/// Completion means a validated handoff, not resolution of the whole rules stack.</summary>
public sealed class GameplayExchange(GameplayOwner owner, TimeProvider? clock = null)
{
    public static readonly TimeSpan ProviderLimit = TimeSpan.FromSeconds(45);
    private readonly object gate = new();
    private readonly TimeProvider time = clock ?? TimeProvider.System;
    private GameplayPhase phase = GameplayPhase.Admitted;
    private bool acknowledged, unknown, inFlight;
    private GameplayFailure? failure;
    public GameplayOwner Owner { get; } = owner ?? throw new ArgumentNullException(nameof(owner));
    public GameplayPhase Phase { get { lock (gate) return phase; } }
    public GameplayFailure? Failure { get { lock (gate) return failure; } }
    public bool CommandAcknowledged { get { lock (gate) return acknowledged; } }
    public GameplayFailurePhase ObservationFailurePhase { get { lock (gate) return acknowledged || unknown
        ? GameplayFailurePhase.ReadbackUnknown : GameplayFailurePhase.Observation; } }

    public void RetainAcknowledgement() { lock (gate) acknowledged = true; }

    public async Task ExecuteAsync(GameCommand command, Func<CancellationToken, Task> dispatch, CancellationToken cancellation = default)
    {
        bool entered = false;
        try {
            cancellation.ThrowIfCancellationRequested();
            lock (gate) {
                if (phase is GameplayPhase.Retired or GameplayPhase.Published || unknown || inFlight)
                    throw new EngineCommandRejectedException("This gameplay operation no longer owns a dispatch.");
                if (Owner.GameId != null && Owner.GameId != command.GameId)
                    throw new EngineCommandRejectedException("This gameplay operation belongs to another game.");
                command.Validate();
                inFlight = true; entered = true; phase = GameplayPhase.Dispatching;
            }
            await ProviderWork.RunAsync(dispatch, ProviderLimit, time, cancellation).ConfigureAwait(false);
            lock (gate) { acknowledged = true; if (phase != GameplayPhase.Retired) phase = GameplayPhase.AwaitingObservation; }
        } catch (Exception error) {
            lock (gate) {
                var failedPhase = !acknowledged && !unknown && (!entered || error is EngineCommandRejectedException)
                    ? GameplayFailurePhase.DispatchRejected : GameplayFailurePhase.DispatchUnknown;
                unknown |= failedPhase == GameplayFailurePhase.DispatchUnknown;
                failure = new(failedPhase, Owner, error);
            }
            throw;
        } finally { if (entered) lock (gate) inFlight = false; }
    }

    public async Task<GameSnapshot?> ObserveAsync(Func<CancellationToken, Task<GameSnapshot?>> observe, GameSnapshot? previous = null,
        Action<GameSnapshot?>? validate = null, CancellationToken cancellation = default)
    {
        lock (gate) {
            if (inFlight) throw new InvalidOperationException("A gameplay provider operation is already running.");
            if (phase == GameplayPhase.Published) throw new InvalidOperationException("This gameplay operation is already published.");
            inFlight = true; if (phase != GameplayPhase.Retired) phase = GameplayPhase.Observing;
        }
        try {
            var state = await ProviderWork.RunAsync(async token => {
                var next = await observe(token).ConfigureAwait(false);
                GameplayObservation.Validate(previous, next, Owner.GameId, Owner.SeatId);
                validate?.Invoke(next);
                return next;
            }, ProviderLimit, time, cancellation).ConfigureAwait(false);
            lock (gate) { if (phase != GameplayPhase.Retired) phase = GameplayPhase.AwaitingPublication; }
            return state;
        } catch (Exception error) { RecordObservationFailure(error); throw; }
        finally { lock (gate) inFlight = false; }
    }

    // AI batches have already performed their bounded provider read. They use
    // the same admission contract before the host mutates policy/receipt state.
    public void Observe(GameSnapshot state, GameSnapshot? previous)
    {
        try {
            lock (gate) {
                if (inFlight || phase == GameplayPhase.Published)
                    throw new InvalidOperationException("This gameplay operation cannot admit another observation.");
            }
            GameplayObservation.Validate(previous, state, Owner.GameId, Owner.SeatId);
            lock (gate) { if (phase != GameplayPhase.Retired) phase = GameplayPhase.AwaitingPublication; }
        } catch (Exception error) { RecordObservationFailure(error); throw; }
    }

    public bool Publish(bool accepted)
    {
        lock (gate) {
            if (phase is GameplayPhase.Retired or GameplayPhase.Published) return false;
            if (!accepted) { phase = GameplayPhase.Retired; return false; }
            if (inFlight || phase != GameplayPhase.AwaitingPublication)
                throw new InvalidOperationException("Gameplay publication requires a validated observation.");
            phase = GameplayPhase.Published; return true;
        }
    }

    public void Retire() { lock (gate) if (phase != GameplayPhase.Published) phase = GameplayPhase.Retired; }

    private void RecordObservationFailure(Exception error)
    {
        lock (gate) failure = new(acknowledged || unknown ? GameplayFailurePhase.ReadbackUnknown : GameplayFailurePhase.Observation, Owner, error);
    }
}
