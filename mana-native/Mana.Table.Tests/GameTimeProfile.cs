using System.Collections.Immutable;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Mana.AI;
using Mana.Contracts;
using Mana.Forge;

namespace Mana.Table;

// Controlled elapsed-time calibration, not natural-game qualification.
internal static class GameTimeProfile
{
    internal static async Task RunAsync(ForgePaths paths, bool unpaced)
    {
        string profile = paths.Profile; Directory.CreateDirectory(profile);
        int beat = unpaced ? 0 : 2400;
        await using var engine = new ForgeEngine(paths); await engine.InitializeAsync();
        var imported = await engine.ImportAsync("Quiet game-time resources", "Deck\n99 Plains\nCommander\n1 Child of Alara");
        var deck = await engine.OpenDeckAsync(imported.Id);
        if (deck.StructureValid == false || deck.Problem.Length > 0 || !deck.Issues.IsEmpty) throw new InvalidDataException("Invalid controlled deck: " + deck.Problem);
        var saved = await engine.SaveDeckAsync(deck.Id, deck.Revision);
        if (saved.SaveError.Length > 0) throw new InvalidDataException(saved.SaveError);
        await engine.EnableAutomatedSeatsAsync();
        var game = await engine.StartSimulationAsync(Enumerable.Repeat("deck:" + saved.Id, 4).ToImmutableArray());
        var recorder = new Recorder(engine, beat);
        Exception? failure = null;
        try {
            await using (var host = new AiTableHost(recorder, seat => new Policy(recorder), 261129,
                diagnostics: recorder, pacing: recorder)) {
                await host.StartAsync();
                await recorder.TargetReached.WaitAsync(TimeSpan.FromSeconds(70));
            }
        } catch (Exception error) { failure = error; }
        finally {
            try { await engine.StopSimulationAsync(game.Id).WaitAsync(TimeSpan.FromSeconds(5)); }
            catch (Exception error) { failure ??= error; }
            recorder.Write(profile, paths.Jar, failure);
        }
        if (failure != null) throw failure;
    }

    private sealed class Policy(Recorder recorder) : IAiPolicy
    {
        private readonly CasualCommanderPolicy inner = new();
        public AiPolicyDescriptor Descriptor => inner.Descriptor;
        public async Task<AiProposal> EvaluateAsync(AiDecisionRequest request, CancellationToken cancellation) {
            long started = Stopwatch.GetTimestamp();
            var result = await inner.EvaluateAsync(request, cancellation);
            recorder.Record("policy:" + request.Frame.Task, started);
            return result;
        }
    }

    private sealed class Recorder(ForgeEngine engine, int beat) : IAutomatedSeatProvider, IAutomatedPriorityContinuation, IAiHostPacing, IAiHostDiagnostics
    {
        private readonly object gate = new();
        private readonly Stopwatch clock = Stopwatch.StartNew();
        private readonly TaskCompletionSource target = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TimedAiHostPacing pacing = new(TimeSpan.FromMilliseconds(beat));
        private readonly List<Sample> samples = [];
        private readonly List<Transition> transitions = [];
        private readonly List<object> events = [];
        private long lastActivity;
        private int lands;
        private readonly List<object> faults = [];
        private readonly Dictionary<PriorityResponseAvailability, int> availability = [];
        private GameSnapshot? last;
        private double? beganPlay, beganPacing, finishedAt;
        private double pacingSeconds;
        private int blockedChecks;
        private ImmutableArray<AiTableProgress> progress = [];
        public Task TargetReached => target.Task;
        public bool SupportsAutomatedPriorityContinuation => engine.SupportsAutomatedPriorityContinuation;
        public bool SupportsAutomatedPriorityResponses => engine.SupportsAutomatedPriorityResponses;
        public long AutomatedPriorityEpoch => engine.AutomatedPriorityEpoch;
        public Task EnableAutomatedSeatsAsync(CancellationToken cancellation = default) => engine.EnableAutomatedSeatsAsync(cancellation);
        public async Task<ImmutableArray<AutomatedSeatObservation>> ObserveAutomatedSeatsAsync(CancellationToken cancellation = default) {
            long started = Stopwatch.GetTimestamp();
            var result = await engine.ObserveAutomatedSeatsAsync(cancellation); Record("observe", started);
            lock (gate) {
                var current = result.FirstOrDefault()?.State;
                if (current != null) {
                    foreach (var entry in current.Activity.Where(entry => entry.Id > lastActivity)) {
                        if (entry.Kind == "land") lands++;
                        var execution = current.Executions?.Occurrences.FirstOrDefault(item => item.Id == entry.ExecutionId);
                        events.Add(new { at = clock.Elapsed.TotalSeconds, current.Turn, current.PhaseKey, entry.Id, entry.Kind, entry.ExecutionId,
                            entry.ExecutionStep, executionKind = execution?.Kind.ToString(), step = execution?.Step.ToString(), parent = execution?.ParentId,
                            changeKind = entry.Change?.Kind });
                    }
                    lastActivity = Math.Max(lastActivity, current.Activity.Select(entry => entry.Id).DefaultIfEmpty().Max());
                    if (current.Turn > 0 && beganPlay == null) beganPlay = clock.Elapsed.TotalSeconds;
                    var transition = new Transition(clock.Elapsed.TotalSeconds, current.Turn, current.PhaseKey, current.PriorityPlayerId,
                        current.DecisionOwnerId, current.ActionClass, current.Stack.Length, current.Activity.Select(a => a.Id).DefaultIfEmpty().Max());
                    if (transitions.LastOrDefault() is not { } prior || prior.Turn != transition.Turn || prior.Phase != transition.Phase
                        || prior.Priority != transition.Priority || prior.Owner != transition.Owner || prior.Class != transition.Class || prior.Stack != transition.Stack)
                        transitions.Add(transition);
                    if (last?.Turn != current.Turn) Console.WriteLine($"{clock.Elapsed.TotalSeconds:F3}s: turn {current.Turn}, {current.PhaseKey}, priority {current.PriorityPlayerId}");
                    last = current;
                    if (current.Turn >= 5) {
                        finishedAt ??= clock.Elapsed.TotalSeconds;
                        if (lands != 4) target.TrySetException(new InvalidDataException("The quiet-turn workload did not contain exactly four land plays."));
                        else target.TrySetResult();
                    }
                }
                foreach (var row in result.Where(row => row.State.Decision?.Payload is PriorityPayload)) {
                    var value = ((PriorityPayload)row.State.Decision!.Payload).ResponseAvailability ?? PriorityResponseAvailability.Unknown;
                    availability[value] = availability.GetValueOrDefault(value) + 1;
                }
            }
            // Stop before policy/continuation can consume the fifth turn. Host
            // disposal cancels this test-only observation barrier.
            if (target.Task.IsCompletedSuccessfully) await Task.Delay(Timeout.Infinite, cancellation);
            return result;
        }
        public async Task ExecuteAutomatedAsync(int seatId, GameCommand command, CancellationToken cancellation = default) {
            long started = Stopwatch.GetTimestamp(); await engine.ExecuteAutomatedAsync(seatId, command, cancellation);
            Record("command:" + command.GetType().Name, started);
        }
        public Task ReportAutomationFaultAsync(string game, int seat, string reason, CancellationToken cancellation = default)
            => engine.ReportAutomationFaultAsync(game, seat, reason, cancellation);
        public async Task<AutomatedPriorityControlResult> ExecuteAutomatedPriorityControlAsync(long epoch, int seat, AutomatedPriorityControl control, CancellationToken cancellation = default) {
            long started = Stopwatch.GetTimestamp(); var result = await engine.ExecuteAutomatedPriorityControlAsync(epoch, seat, control, cancellation);
            Record("control:" + control.GetType().Name, started); return result;
        }
        public void Observe(ImmutableArray<AiTableProgress> current) {
            pacing.Observe(current); progress = current; MeasurePacing();
        }
        public bool Ready(string game, int seat) {
            bool ready = pacing.Ready(game, seat); if (!ready) blockedChecks++; MeasurePacing(); return ready;
        }
        private void MeasurePacing() {
            bool blocked = progress.Any(row => !pacing.Ready(row.GameId, row.SeatId));
            if (blocked && beganPacing == null) beganPacing = clock.Elapsed.TotalSeconds;
            else if (!blocked && beganPacing is { } since) { pacingSeconds += clock.Elapsed.TotalSeconds - since; beganPacing = null; }
        }
        public void Report(AiHostFault fault, Exception? error) {
            lock (gate) faults.Add(new { fault, error = error?.ToString() });
            target.TrySetException(new InvalidDataException("AI host fault: " + fault.ReasonCode, error));
        }
        public void Record(string kind, long started) { lock (gate) samples.Add(new(kind, clock.Elapsed.TotalSeconds, Stopwatch.GetElapsedTime(started).TotalMilliseconds)); }
        public void Write(string profile, string jar, Exception? error) {
            lock (gate) {
                var json = new JsonSerializerOptions { WriteIndented = true };
                var totals = samples.GroupBy(s => s.Kind).Select(group => new { kind = group.Key, count = group.Count(),
                    totalMs = group.Sum(s => s.Ms), medianMs = group.OrderBy(s => s.Ms).ElementAt(group.Count() / 2).Ms, maxMs = group.Max(s => s.Ms) });
                double ended = finishedAt ?? clock.Elapsed.TotalSeconds;
                var value = new { workload = "four-quiet-turns.v1", seed = 261129, beatMilliseconds = beat, landPlays = lands, elapsedSeconds = ended,
                    openingSeconds = beganPlay,
                    playSeconds = beganPlay == null ? (double?)null : ended - beganPlay,
                    pacingSeconds = pacingSeconds + (beganPacing == null ? 0 : ended - beganPacing.Value), blockedChecks,
                    availability = availability.Select(a => new { kind = a.Key.ToString(), samples = a.Value }), totals, transitions, samples, events, faults,
                    engineSha256 = Hash(jar), aiAssemblySha256 = Hash(typeof(AiTableHost).Assembly.Location), error = error?.ToString(),
                    scope = "Four real automated seats with 99 Plains and Child of Alara; stopped at turn five. Controlled quiet-turn timing with the production AI host and provider, not a natural game or human UI approval." };
                File.WriteAllText(Path.Combine(profile, "timing.json"), JsonSerializer.Serialize(value, json));
                Console.WriteLine(JsonSerializer.Serialize(new { value.playSeconds, value.pacingSeconds, value.elapsedSeconds, totals, value.error }, json));
            }
        }
        private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        private sealed record Sample(string Kind, double At, double Ms);
        private sealed record Transition(double At, int Turn, string Phase, int? Priority, int? Owner, string Class, int Stack, long Activity);
    }
}
