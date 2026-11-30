using System.Collections.Immutable;
using System.Reflection;
using Mana.AI;
using Mana.Contracts;

internal static class AiGameTimeRegression
{
    internal static void Run(Action<bool, string> check)
    {
        var clock = new Clock(); var pacing = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
        void Observe(GameSnapshot state) => pacing.Observe([Progress(state)]);
        var state = State(); Observe(state);
        state = state with { Activity = [Event(1, "mulligan", 0, "PREGAME")] }; Observe(state);
        check(pacing.Ready(state.Id, 0), "A public mulligan count does not add a 2.4-second AI reading cooldown");
        state = state with { Turn = 1, ActivePlayerId = 1, PhaseKey = "UPKEEP", Activity = state.Activity.Add(Event(2, "turn")) };
        Observe(state);
        check(pacing.Ready(state.Id, 0), "A turn-start announcement does not block an otherwise ready AI");
        state = state with { PhaseKey = "DRAW", Activity = state.Activity.Add(Event(3, "moved", phase: "DRAW")).Add(Event(4, "draw", phase: "DRAW")) };
        Observe(state);
        check(pacing.Ready(state.Id, 0), "Anonymous uncaused draw-step progress does not impose another reading timer");
        state = state with { PhaseKey = "MAIN1", Activity = state.Activity.Add(Event(5, "land", phase: "MAIN1")) }; Observe(state);
        check(!pacing.Ready(state.Id, 0), "A real land play still starts its normal readable announcement");
        state = state with { Turn = 2, ActivePlayerId = 2, PhaseKey = "UPKEEP", Activity = state.Activity.Add(Event(6, "turn", 2)) }; Observe(state);
        clock.Advance(2399);
        check(!pacing.Ready(state.Id, 0), "Routine progress cannot shorten an existing unfinished meaningful-play beat");
        clock.Advance(1);
        check(pacing.Ready(state.Id, 0), "Routine progress does not restart the meaningful play's original timer");

        foreach (var entry in new[] {
            Event(1, "moved", phase: "DRAW"),
            Event(1, "draw", phase: "MAIN1"),
            Event(1, "draw", phase: "DRAW") with { Cause = new("source", "Source", "Ability", 1) },
            Event(1, "draw", phase: "DRAW") with { ExecutionId = "effect" },
            Event(1, "mulligan", 1, "MAIN1"),
            Event(1, "damage", phase: "DRAW"),
            Event(1, "unknown", phase: "DRAW"),
            Event(2, "turn")
        }) {
            var guarded = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
            guarded.Observe([Progress(State())]);
            guarded.Observe([Progress(State() with { PhaseKey = entry.PhaseKey, Activity = [entry] })]);
            check(!guarded.Ready("routine-game", 0),
                "An unpaired, caused, non-routine or gapped " + entry.Kind + " event keeps the conservative announcement");
        }
        var rolling = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
        var prior = State() with { Turn = 1, Activity = [Event(1, "damage"), Event(2, "turn")] };
        rolling.Observe([Progress(prior)]);
        rolling.Observe([Progress(prior with { Turn = 2, ActivePlayerId = 2,
            Activity = [Event(2, "turn"), Event(3, "turn", 2)] })]);
        check(rolling.Ready("routine-game", 0), "A retained unchanged history suffix supports routine progress after old-prefix expiry");
        var legacy = new TimedAiHostPacing(TimeSpan.FromSeconds(2.4), clock);
        legacy.Observe([Progress(State() with { Executions = null })]);
        legacy.Observe([Progress(State() with { Turn = 1, ActivePlayerId = 1, Executions = null, Activity = [Event(1, "turn")] })]);
        check(!legacy.Ready("routine-game", 0), "Missing execution metadata retains conservative legacy turn pacing");
    }

    private static AiTableProgress Progress(GameSnapshot state) => (AiTableProgress)typeof(AiTableProgress)
        .GetMethod("From", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [state])!;

    private static ActivityEntry Event(long id, string kind, int turn = 1, string phase = "UPKEEP")
        => new(id, turn, phase, kind, 1, "Engine-provided public event", null, null);
    private static GameSnapshot State() => new("routine-game", "playing", null, null, 0, 0, "Pregame", "PREGAME", 0,
        Enumerable.Range(0, 4).Select(id => new Player(id, "Seat " + id, 40, false, false,
            ImmutableDictionary<string, int>.Empty, [])).ToImmutableArray(), [], null, null) {
                StackActionVersion = 0, ResolutionChoiceVersion = 0, Executions = new(1, 0, [], []) };
    private sealed class Clock : TimeProvider
    {
        private long ticks;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => ticks;
        internal void Advance(int milliseconds) => ticks += TimeSpan.FromMilliseconds(milliseconds).Ticks;
    }
}
