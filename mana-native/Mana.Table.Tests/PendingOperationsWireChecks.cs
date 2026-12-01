using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Mana.Contracts;
using Mana.Forge;

namespace Mana.Table;

internal static class PendingOperationsWireChecks
{
    internal static void Run(Action<bool, string> check)
    {
        var graphJson = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter(allowIntegerValues: false) } };
        var wire = JsonNode.Parse("""
            {"id":"pending-operations","status":"playing","viewerId":0,"turn":3,"phaseKey":"MAIN1",
             "players":[{"id":0,"name":"Actor","life":3,"mana":{},"zones":[]},
                        {"id":1,"name":"Opponent","life":40,"mana":{},"zones":[]}],
             "stack":[{"id":"spell-1","name":"Pending spell","text":"","ability":false,"kind":"spell","controllerId":1,
                       "card":{"name":"Pending spell","visualId":"spell-face","combatId":"spell-face"}}]}
            """)!;
        GameSnapshot Decode(JsonNode node) => ForgeSnapshotDecoder.Decode(JsonSerializer.SerializeToElement(node))!;
        bool Reject(JsonNode node) { try { Decode(node); return false; } catch (IOException) { return true; } }
        bool Quarantined(JsonNode node, int index = 0) => Decode(node).Stack[index].OperationGraph == ActionOperationGraph.Unknown;
        var legacy = Decode(wire);
        check(legacy.Stack[0].OperationGraph == ActionOperationGraph.Unknown,
            "An older provider's absent pending graph stays explicitly unknown rather than deriving effects from spell wording");

        var source = new SemanticEntity("source", SemanticEntityKind.Card, "spell-face", ControllerId: 1, OwnerId: 1);
        var player = new SemanticEntity("recipient", SemanticEntityKind.Player, PlayerId: 0, ControllerId: 0);
        var node = new ActionOperation(0, ActionEffectKind.Damage) {
            Knowledge = SemanticKnowledge.Known, Amount = 3, AmountKnowledge = SemanticKnowledge.Known, ActorPlayerId = 1,
            Sources = new(SemanticKnowledge.Known, EffectRecipientBinding.Source, null, [source]),
            Recipients = new(SemanticKnowledge.Known, EffectRecipientBinding.Targets, 0, [player]),
            Targets = new(SemanticKnowledge.Known, 1, 1, [player])
        };
        var graph = new ActionOperationGraph(SemanticKnowledge.Known, 0, [node]);
        JsonNode WithGraph(ActionOperationGraph value) {
            var changed = wire.DeepClone(); changed["stack"]![0]!["operationGraph"] = JsonSerializer.SerializeToNode(value, graphJson);
            return changed;
        }
        var state = Decode(WithGraph(graph));
        check(state.Stack[0].OperationGraph is { Knowledge: SemanticKnowledge.Known, Operations.Length: 1 }
                && state.Stack[0].OperationGraph.Operations[0].Targets!.Candidates[0].PlayerId == 0
                && state.Decision == null && !GameCommandPermissions.Allows(state, new SelectPlayer(state.Id, "invented", 0)),
            "The shipping adapter retains actual pending damage and its chosen recipient without granting a target or response command");
        var rejected = new List<StackOperationIssue>();
        var mismatchedWire = WithGraph(graph with { Operations = [node with { ActorPlayerId = 0 }] });
        var mismatch = ForgeSnapshotDecoder.Decode(JsonSerializer.SerializeToElement(mismatchedWire), reportStackIssue: rejected.Add)!;
        check(mismatch.Stack[0].OperationGraph == ActionOperationGraph.Unknown
                && mismatch.Stack[0].Id == state.Stack[0].Id && mismatch.Players.Select(player => (player.Id, player.Life)).SequenceEqual(state.Players.Select(player => (player.Id, player.Life)))
                && rejected is [{ Reason: "ControllerMismatch" }],
            "A rejected optional stack description cannot turn an otherwise valid running game into a synchronization failure");

        JsonNode TerminalWire(string effect) {
            var changed = wire.DeepClone();
            changed["stack"]![0]!["operationGraph"] = JsonNode.Parse("""
                {"knowledge":"Known","rootId":0,"operations":[
                  {"id":0,"effect":"LoseGame","knowledge":"Known","actorPlayerId":1,
                   "sources":{"knowledge":"Known","binding":"Source","entities":[
                     {"id":"source","kind":"Card","cardId":"spell-face","controllerId":1,"ownerId":1}]},
                   "recipients":{"knowledge":"Known","binding":"Actor","entities":[
                     {"id":"acting-player","kind":"Player","playerId":1}]}}]}
                """);
            changed["stack"]![0]!["operationGraph"]!["operations"]![0]!["effect"] = effect;
            return changed;
        }
        foreach (var outcome in new[] { (Name: "LoseGame", Effect: ActionEffectKind.LoseGame), (Name: "WinGame", Effect: ActionEffectKind.WinGame) }) {
            var terminal = Decode(TerminalWire(outcome.Name));
            var operation = terminal.Stack[0].OperationGraph.Operations.Single();
            check(operation.Effect == outcome.Effect && operation.ActorPlayerId == 1 && operation.Amount == null
                && operation.Sources.Entities.Single().CardId == "spell-face"
                && operation.Recipients is { Knowledge: SemanticKnowledge.Known, Binding: EffectRecipientBinding.Actor, Entities.Length: 1 }
                && operation.Recipients.Entities[0].PlayerId == 1
                && terminal.Players.Single(participant => participant.Id == 0).Life == 3 && terminal.Players.Single(participant => participant.Id == 1).Life == 40
                && terminal.Status == "playing" && terminal.Decision == null,
                "An ordinary human stack snapshot retains literal " + outcome.Name + " and its exact actor without converting the pending outcome to a life change or completed result");
        }
        var scheduledWire = TerminalWire("Draw");
        var scheduledGraph = scheduledWire["stack"]![0]!["operationGraph"]!;
        scheduledGraph["knowledge"] = "Unknown";
        var scheduledRoot = scheduledGraph["operations"]![0]!;
        scheduledRoot["amount"] = 1; scheduledRoot["amountKnowledge"] = "Known";
        scheduledRoot["links"] = JsonNode.Parse("""[{"operationId":1,"kind":"Scheduled"}]""");
        ((JsonArray)scheduledGraph["operations"]!).Add(JsonNode.Parse("""
            {"id":1,"effect":"LoseGame","knowledge":"Unknown","actorPlayerId":1,"conditional":true,
             "sources":{"knowledge":"Unknown","binding":"Unknown","entities":[]},
             "recipients":{"knowledge":"Unknown","binding":"Unknown","entities":[]}}
            """));
        var scheduled = Decode(scheduledWire).Stack[0].OperationGraph;
        check(scheduled.Knowledge == SemanticKnowledge.Unknown
            && scheduled.Operations[0].Links.Single() is { Kind: OperationLinkKind.Scheduled, OperationId: 1 }
            && scheduled.Operations[1] is { Effect: ActionEffectKind.LoseGame, Knowledge: SemanticKnowledge.Unknown, ActorPlayerId: 1, Conditional: true, Amount: null }
            && scheduled.Operations[1].Sources is { Knowledge: SemanticKnowledge.Unknown, Binding: EffectRecipientBinding.Unknown, Entities.Length: 0 }
            && scheduled.Operations[1].Recipients is { Knowledge: SemanticKnowledge.Unknown, Binding: EffectRecipientBinding.Unknown, Entities.Length: 0 },
            "The real human snapshot decoder keeps a scheduled defeat recipe distinct from immediate sequence effects and preserves unknown future source and recipient bindings");
        foreach (string invalid in new[] { "effect-string", "effect-integer", "link-string", "link-integer" }) {
            var changed = scheduledWire.DeepClone();
            var operation = changed["stack"]![0]!["operationGraph"]!["operations"]![0]!;
            if (invalid == "effect-string") operation["effect"] = "FutureTerminalOutcome";
            if (invalid == "effect-integer") operation["effect"] = (int)ActionEffectKind.WinGame;
            if (invalid == "link-string") operation["links"]![0]!["kind"] = "FutureScheduledRelation";
            if (invalid == "link-integer") operation["links"]![0]!["kind"] = (int)OperationLinkKind.Scheduled;
            check(Quarantined(changed), "Undeclared enum strings and integer encodings cannot enter optional stack analysis or interrupt the match: " + invalid);
        }
        foreach (var invalid in new[] {
            graph with { RootId = 77 }, graph with { Operations = [node, node] },
            graph with { Operations = [node with { Links = [new(0, OperationLinkKind.Sequence)] }] },
            graph with { Operations = [node with { Links = [new(77, OperationLinkKind.Sequence)] }] },
            graph with { Operations = [node with { Conditional = true }] },
            graph with { Operations = [node with { Costs = [new(ActionCostKind.Mana, 2, false, "")] }] },
            graph with { Operations = [node with { Targets = new(SemanticKnowledge.Known, 0, 1, [player]) }] },
            graph with { Operations = [node with { Recipients = node.Recipients with { Entities = [player with { PlayerId = 77 }] } }] },
            graph with { Operations = [node with { Sources = node.Sources with { Entities = [source with { CardId = "hidden-library-face" }] } }] }
        }) {
            bool strict = false;
            try { new ActionOperationValidation(state).ValidateCommitted(state.Stack[0] with { OperationGraph = invalid }); }
            catch (ActionOperationValidationException) { strict = true; }
            check(strict && Quarantined(WithGraph(invalid)),
                "Malformed, hypothetical, cyclic and undisclosed descriptions are rejected by semantic validation and removed without rejecting authoritative game state");
        }
        var absentOperations = WithGraph(graph); absentOperations["stack"]![0]!["operationGraph"]!["Operations"] = null;
        check(Quarantined(absentOperations), "A null optional operation collection becomes unavailable analysis rather than stopping the game");
        var concealed = WithGraph(graph); concealed["stack"]![0]!["card"]!["faceDown"] = true;
        check(Quarantined(concealed), "A concealed pending spell's operation graph is removed before any consumer can inspect its printing");

        var counter = new SemanticEntity("target-spell", SemanticEntityKind.Spell, "spell-face", ControllerId: 1, OwnerId: 1) { StackItemId = "spell-1" };
        var counterNode = new ActionOperation(0, ActionEffectKind.CounterSpell) {
            Knowledge = SemanticKnowledge.Known, ActorPlayerId = 0,
            Sources = new(SemanticKnowledge.Known, EffectRecipientBinding.Source, null,
                [new("counter-source", SemanticEntityKind.Card, "counter-face", ControllerId: 0, OwnerId: 0)]),
            Recipients = new(SemanticKnowledge.Known, EffectRecipientBinding.Targets, 0, [counter]),
            Targets = new(SemanticKnowledge.Known, 1, 1, [counter])
        };
        var counterWire = WithGraph(graph);
        var stack = (JsonArray)counterWire["stack"]!;
        var copy = stack[0]!.DeepClone(); copy["id"] = "spell-2"; stack.Add(copy);
        var response = JsonNode.Parse("""
            {"id":"counter","name":"Counter","text":"","ability":false,"kind":"spell","controllerId":0,
             "card":{"name":"Counter","visualId":"counter-face","combatId":"counter-face"}}
            """)!;
        response["operationGraph"] = JsonSerializer.SerializeToNode(new ActionOperationGraph(SemanticKnowledge.Known, 0, [counterNode]), graphJson);
        stack.Add(response);
        var exact = Decode(counterWire);
        check(exact.Stack[2].OperationGraph.Operations[0].Targets!.Candidates[0].StackItemId == "spell-1",
            "Counter semantics distinguish actual stack occurrences even when multiple actions share the same source portrait");
        foreach (string invalidId in new[] { "missing-stack-item", "" }) {
            var invalid = counterWire.DeepClone();
            invalid["stack"]![2]!["operationGraph"]!["Operations"]![0]!["Targets"]!["Candidates"]![0]!["StackItemId"] = invalidId;
            check(Quarantined(invalid, 2) && Decode(invalid).Stack[0].OperationGraph.Knowledge == SemanticKnowledge.Known,
                "An absent or ambiguous optional counter binding removes only that description and preserves independently valid pending operations");
        }
        foreach (string failure in new[] { "identity", "kind", "targets", "viewer" }) {
            var invalid = wire.DeepClone();
            if (failure == "identity") invalid["stack"]![0]!["id"] = null;
            if (failure == "kind") invalid["stack"]![0]!["kind"] = "unrecognized";
            if (failure == "targets") invalid["stack"]![0]!["targets"] = null;
            if (failure == "viewer") invalid["viewerId"] = 99;
            check(Reject(invalid), "Invalid authoritative match state still fails closed: " + failure);
        }
        var next = mismatchedWire.DeepClone();
        next["revision"] = 2; next["boardRevision"] = 2;
        next["prompt"] = JsonNode.Parse("""{"id":"next-response","kind":"input","task":"priority","ok":"Pass","okEnabled":true}""");
        next["decisionOwnerId"] = 0; next["priorityPlayerId"] = 0;
        var scope = new ForgeCommandScope(); scope.ObserveRaw(JsonSerializer.SerializeToElement(mismatchedWire));
        var advanced = scope.ObserveRaw(JsonSerializer.SerializeToElement(next))!;
        var command = scope.Encode(new PassPriority(advanced.Id, advanced.Decision!.Id));
        check(command["sessionId"]?.ToString() == advanced.Id && advanced.Revision == 2,
            "The same game continues to its next real response and encodes the exact offered pass after optional stack analysis was rejected");
    }
}
