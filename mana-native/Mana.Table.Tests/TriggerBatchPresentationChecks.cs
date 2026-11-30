using System.Collections.Immutable;
using Mana.Contracts;
using Mana.Renderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;
using Point = Microsoft.Xna.Framework.Point;

namespace Mana.Table;

// Authored presentation checkpoints. SpringleafTributeBatchTest separately
// exercises the actual cast, X payment, 28 tokens and all Forge resolutions.
internal static class TriggerBatchPresentationChecks
{
    internal static GameSnapshot State(int completed = 0)
    {
        var tribute = new Card { VisualId = "batch-tribute", Name = "Tribute to the World Tree", Type = "Enchantment", ManaCost = "{G}{G}{G}",
            Text = "Whenever a creature you control enters, draw a card if its power is 3 or greater. Otherwise, put two +1/+1 counters on it." };
        var parade = new Card { VisualId = "batch-parade", Name = "Springleaf Parade", Type = "Enchantment", ManaCost = "{X}{G}{G}" };
        var tokens = Enumerable.Range(0, 28).Select(index => new Card { VisualId = "batch-token-" + index, Name = "Shapeshifter",
            GamePieceType = "token", ArtSet = "tclb", CollectorNumber = "22", Type = "Token Creature — Shapeshifter",
            Power = index < completed ? 3 : 1, Toughness = index < completed ? 3 : 1,
            Text = "Changeling\n{T}: Add one mana of any color.", Counters = index < completed
                ? ImmutableDictionary<string, int>.Empty.Add("+1/+1", 2) : ImmutableDictionary<string, int>.Empty }).ToImmutableArray();
        var occurrences = Enumerable.Range(0, 28).Select(index => new ExecutionOccurrence("batch-execution-" + index, "batch-execution-" + index,
            ExecutionKind.Trigger, index < completed ? ExecutionStep.Complete : ExecutionStep.Stack) { ActorPlayerId = 0,
                SourceCardId = tribute.VisualId, SourceName = tribute.Name, Outcome = index < completed ? ExecutionOutcome.Resolved : null }).ToImmutableArray();
        var stack = Enumerable.Range(completed, 28 - completed).Select(index => new StackItem(tribute.Name,
            "Put two +1/+1 counters on the creature that entered.", StackActionKind.TriggeredAbility, tribute) {
                Id = "batch-stack-" + index, ExecutionId = occurrences[index].Id, ControllerId = 0,
                Repetition = new("tribute-entered", tribute.VisualId)
            }).ToImmutableArray();
        return new("tribute-batch-review", "playing", null, null, 0, 33, "Main phase", "MAIN1", 0,
            Enumerable.Range(0, 4).Select(seat => new Player(seat, seat == 0 ? "You" : "Opponent " + seat, 40, seat == 0, false,
                ImmutableDictionary<string, int>.Empty, [new("Battlefield", seat == 0 ? 30 : 0, seat == 0 ? [tribute, parade, .. tokens] : [], null),
                    new("Hand", 0, [], null), new("Library", 60, [], null), new("Graveyard", 0, [], null), new("Exile", 0, [], null),
                    new("Command", 0, [], null)])).ToImmutableArray(), stack, null,
            new("batch-priority-" + completed, new(), new PriorityPayload(new("Resolve", true)))) {
                Revision = completed + 1, BoardRevision = completed + 1, DecisionOwnerId = 0, PriorityPlayerId = 0,
                StackInterruptionVersion = 10 + completed, StackActionVersion = 1, ResolutionChoiceVersion = 1,
                Executions = new(1, completed, occurrences, occurrences.Take(completed).Select((item, index) =>
                    new ExecutionTransition(index + 1, item.Id, ExecutionStep.Complete) { Outcome = ExecutionOutcome.Resolved }).ToImmutableArray())
            };
    }

    internal static void Run(string profile, Action<bool, string> check)
    {
        foreach (var size in new[] { new Point(1000, 740), new Point(1540, 980) }) {
            string path = Path.Combine(profile, "tribute-batch-" + size.X); Directory.CreateDirectory(path);
            new PlayPreferences { Automatic = false, ReducedMotion = true, Sounds = false, TextScale = 1.3f }.Save(path);
            var engine = new InteractionScenarioEngine(); engine.Present(State());
            int completed = 0;
            engine.ReplyOverride = reply => { engine.Replies.Add(reply); engine.Present(State(++completed)); return Task.CompletedTask; };
            using var run = new PresentationRun(TestTableServices.For(engine), path, engine.State, size);
            run.EnableLiveTableStudy();
            Point pointer = new(-100, -100);
            void Tick(ButtonState left = ButtonState.Released) {
                var physical = RenderViewport.Fit(size, run.View.DesignHeight).ToPhysical(pointer.ToVector2());
                run.Tick(TimeSpan.FromSeconds(1d / 60), new((int)physical.X, (int)physical.Y, 0, left, default, default, default, default));
            }
            void Until(Func<bool> ready) {
                var until = DateTime.UtcNow.AddSeconds(12);
                while (!ready() && DateTime.UtcNow < until) { Tick(); Thread.Sleep(1); }
                check(ready(), "The Tribute batch journey reaches its next owned checkpoint at " + size);
            }
            Tick(); Tick();
            CompleteActionLabelChecks.Run(run.Frame, "stack-resolution-arm", "Resolve all 28", check);
            CompleteActionLabelChecks.Run(run.Frame, "confirm", "Resolve one", check);
            var batch = run.Frame.Hits.Single(hit => hit.Id == "stack-resolution-arm");
            check(batch.Bounds.Top < run.Frame.Hits.Single(hit => hit.Id == "confirm").Bounds.Top,
                "The counted finite batch is the prominent first resolution choice, with a separate single action at " + size);
            check(engine.Replies.Count == 0, "Reading 28 pending triggers never starts resolving them");
            pointer = batch.Bounds.Center; Tick(ButtonState.Pressed); Tick(); pointer = new(-100, -100);
            Until(() => completed == 28 && !run.View.Busy && !run.View.ResolvingCapturedStack);
            check(engine.Replies.Count == 28 && engine.Replies.All(reply => reply is PassPriority)
                && run.View.Match!.Stack.IsEmpty && run.View.Match.PhaseKey == "MAIN1",
                "One deliberate pointer gesture sends 28 individually scoped current priority passes and ends at the same main phase");
            check(run.View.FiniteResolutionProgress is { CapturedCount: 28, CompletedCount: 28, RemainingCount: 0 },
                "The batch completion counts all28 accepted terminal receipts rather than guessing from disappearing stack entries");
        }
    }
}
