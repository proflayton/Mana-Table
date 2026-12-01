using System.Text.Json;
using System.Text.Json.Nodes;
using Mana.Contracts;
using Mana.Forge;

namespace Mana.Table;

// Controlled fault injection through actual child pipes, provider decoding,
// owned observations and command dispatch. This is not a Magic rules replay.
internal static class StackAnalysisProtocolProbe
{
    internal const string Marker = "--stack-analysis-protocol-probe";
    internal static int Serve()
    {
        Console.WriteLine(JsonSerializer.Serialize(new { @event = "ready", protocolVersion = ForgeProtocol.Version,
            capabilities = ForgeProtocol.RequiredCapabilities.Add("owned-decision-observation") }));
        Console.Out.Flush();
        int step = 0;
        string? line;
        while ((line = Console.ReadLine()) != null) {
            using var request = JsonDocument.Parse(line);
            var raw = request.RootElement;
            string method = raw.GetProperty("method").GetString()!;
            object result;
            if (method == "matchState") result = State(step);
            else if (method == "matchDecisionObservation") {
                step = Math.Max(step, 1);
                result = new { state = State(step), domain = new { version = 1, coverage = "Complete", sources = new object[0],
                    actions = new object[0], poolManaColors = new object[0] }, semantics = new { } };
            } else if (method == "matchAction") {
                var command = raw.GetProperty("params");
                if (step != 1 || command.GetProperty("promptId").GetString() != "response"
                    || command.GetProperty("action").GetString() != "passPriority") throw new InvalidOperationException("Unexpected probe command.");
                step = 2; result = new { accepted = true };
            } else result = new { accepted = true };
            Console.WriteLine(JsonSerializer.Serialize(new { id = raw.GetProperty("id").GetInt64(), result }));
            Console.Out.Flush();
        }
        return 0;
    }

    private static JsonNode State(int step)
    {
        var state = JsonNode.Parse("""
            {"id":"stack-analysis-game","status":"playing","viewerId":0,"revision":1,"boardRevision":1,
             "turn":20,"phaseKey":"DRAW","activePlayerId":1,
             "players":[{"id":0,"name":"You","life":36,"mana":{},"zones":[]},
                        {"id":1,"name":"Opponent","life":45,"mana":{},"zones":[]}],
             "stack":[{"id":"pending","name":"Public ability","text":"Draw a card.","ability":true,"kind":"triggered","controllerId":1,
              "card":{"name":"Public ability source","visualId":"source"},
              "operationGraph":{"knowledge":"Unknown","rootId":0,"operations":[
               {"id":0,"effect":"Draw","knowledge":"Unknown","actorPlayerId":0}]}}]}
            """)!;
        state["revision"] = step + 1; state["boardRevision"] = step + 1;
        if (step == 1) {
            state["decisionOwnerId"] = 0; state["priorityPlayerId"] = 0;
            state["prompt"] = JsonNode.Parse("""{"id":"response","kind":"input","task":"priority","ok":"Pass","okEnabled":true}""");
        }
        if (step == 2) { state["stack"] = new JsonArray(); state["turn"] = 21; }
        return state;
    }

    internal static async Task RunAsync(string profile, Action<bool, string> check)
    {
        string path = Path.Combine(profile, "stack-analysis-provider"); Directory.CreateDirectory(path);
        var sink = new EngineDiagnosticsChecks.Sink(hold: EngineDiagnosticStage.Writing, synchronousHold: true);
        var engine = new ForgeEngine(new(Path.Combine(AppContext.BaseDirectory, "Mana.Table.Tests.exe"), Marker, "probe", path),
            null, _ => sink);
        try {
            await engine.InitializeAsync().WaitAsync(TimeSpan.FromSeconds(5));
            var waiting = await engine.ObserveAsync().WaitAsync(TimeSpan.FromSeconds(5));
            check(waiting is { Status: "playing", Decision: null } && waiting.Stack[0].OperationGraph == ActionOperationGraph.Unknown,
                "The real provider admits a running game while rejecting optional metadata with the reported committed-controller exception");
            await sink.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
            await engine.ObserveAsync().WaitAsync(TimeSpan.FromSeconds(5));
            var response = await engine.ObserveDecisionAsync().WaitAsync(TimeSpan.FromSeconds(5));
            check(response?.State.Decision?.Id == "response" && response.State.Stack[0].OperationGraph == ActionOperationGraph.Unknown,
                "The shared owned human/AI observation path retains the next genuine response after the optional description failed");
            await engine.ExecuteAsync(new PassPriority(response!.State.Id, response.State.Decision!.Id)).WaitAsync(TimeSpan.FromSeconds(5));
            var next = await engine.ObserveAsync().WaitAsync(TimeSpan.FromSeconds(5));
            check(next is { Turn: 21, Status: "playing", Stack.Length: 0 },
                "A real child-process exchange accepts the current pass and advances the game despite a blocked diagnostics file sink");
            string tail = engine.DiagnosticTail;
            check(tail.Contains("reason=ControllerMismatch", StringComparison.Ordinal)
                    && tail.Split("Optional stack analysis rejected:", StringSplitOptions.None).Length == 2
                    && !tail.Contains("Public ability", StringComparison.Ordinal),
                "The rejected description records one bounded structural diagnostic across polls and observation ports without copying card data");
        } finally {
            sink.Release.TrySetResult();
            await engine.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(5));
        }
    }
}
