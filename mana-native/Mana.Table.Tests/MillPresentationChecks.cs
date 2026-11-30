using System.Collections.Immutable;
using Mana.Contracts;
using Mana.Renderer;
using Mana.Table.Presentation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;

namespace Mana.Table;

internal static class MillPresentationChecks
{
    internal static GameSnapshot Before(int seats = 4)
    {
        var template = PresentationSmoke.Example();
        return template with { Id = "mill-presentation", Revision = 1, BoardRevision = 1,
            Combat = null, Stack = [], Activity = [], Decision = null, ActionClass = "",
            Phase = "Main phase", PhaseKey = "MAIN1", Notices = [],
            Players = Enumerable.Range(0, seats).Select(id => new Player(id, id == 0 ? "You" : "Opponent " + id,
                40, id == 0, false, ImmutableDictionary<string, int>.Empty,
                [new("Library", 120, [], null), new("Graveyard", 0, [], null), new("Exile", 0, [], null),
                 new("Hand", id == 0 ? 0 : 4, [], null), new("Command", 0, [], null),
                 new("Battlefield", id == 0 ? 2 : 0, id != 0 ? [] : [
                    new() { VisualId = "mill-explorer", Name = "Icetill Explorer", Type = "Creature — Insect Scout", Power = 2, Toughness = 4 },
                    new() { VisualId = "mill-chorus", Name = "Elven Chorus", Type = "Enchantment" }], null)])).ToImmutableArray()
        };
    }

    internal static GameSnapshot Milled(GameSnapshot before, int player = 0, int count = 3, long firstId = 1)
    {
        var cards = Enumerable.Range(0, count).Select(i => new Card {
            VisualId = $"milled-{player}-{firstId}-{i}", Name = i % 3 == 0 ? "Mossborn Hydra" : i % 3 == 1 ? "Bala Ged Recovery" : "Forest",
            Type = i % 3 == 0 ? "Creature — Elemental Hydra" : i % 3 == 1 ? "Sorcery" : "Basic Land — Forest",
            Power = i % 3 == 0 ? 1 : null, Toughness = i % 3 == 0 ? 1 : null
        }).ToImmutableArray();
        return before with { Revision = before.Revision + 1, BoardRevision = before.BoardRevision + 1,
            Players = before.Players.Select(p => p.Id != player ? p : p with { Zones = p.Zones.Select(zone => zone.Name == "Library"
                ? zone with { Count = zone.Count - count, TopCard = null }
                : zone.Name == "Graveyard" ? zone with { Count = zone.Count + count, Cards = [.. zone.Cards, .. cards] } : zone).ToImmutableArray() }).ToImmutableArray(),
            Activity = [.. before.Activity, .. cards.Select((card, i) => new ActivityEntry(firstId + i, before.Turn, before.PhaseKey,
                "moved", player, card.Name + " moved from library to graveyard.", card.VisualId, card.Name) {
                    Impact = new("zone", 1, card.VisualId, card.Name, SourceCardId: "mill-explorer", SourceName: "Icetill Explorer",
                        RecipientControllerId: player, FromZone: "Library", ToZone: "Graveyard") })]
        };
    }

    internal static void Run(Action<bool, string> check)
    {
        var before = Before(); var after = Milled(before, 2);
        var cursor = new PublicActivityCursor(); var feedback = new MillFeedback();
        feedback.Observe(cursor.Observe(null, before), 0);
        feedback.Observe(cursor.Observe(before, after), 1);
        check(feedback.Cues.Count == 3 && feedback.Cues.All(cue => cue.PlayerId == 2)
            && feedback.Cues.Select(cue => MillFeedback.CurrentCard(after, cue)?.Name).SequenceEqual(["Mossborn Hydra", "Bala Ged Recovery", "Forest"]),
            "Typed mill events animate every newly public card, including an MDFC front face, at its graveyard owner rather than the milling source's controller");
        var starts = feedback.Cues.Select(cue => cue.Started).ToArray();
        feedback.Observe(cursor.Observe(after, after with { Revision = 9 }), 1.2);
        check(feedback.Cues.Select(cue => cue.Started).SequenceEqual(starts), "Repeated observations do not duplicate or restart a mill burst");
        var moved = after with { Players = after.Players.Select(p => p.Id != 2 ? p : p with {
            Zones = p.Zones.Select(zone => zone.Name == "Graveyard" ? zone with { Cards = [], Count = 0 } : zone).ToImmutableArray()
        }).ToImmutableArray() };
        feedback.Observe(cursor.Observe(after, moved), 1.3);
        check(feedback.Cues.Count == 0, "A milled card leaving the current public graveyard immediately revokes its portrait and flight");
        feedback.Observe(cursor.Observe(null, after), 2);
        check(feedback.Cues.Count == 0, "Joining or reconnecting to retained mill history establishes a baseline without replaying it");
        var anonymous = after with { Activity = after.Activity.Select(a => a with { CardId = null, CardName = null,
            Impact = a.Impact! with { CardId = null, CardName = null } }).ToImmutableArray() };
        cursor.Clear(); feedback.Observe(cursor.Observe(null, before), 2.5);
        feedback.Observe(cursor.Observe(before, anonymous), 3);
        check(feedback.Cues.Count == 0, "Anonymous zone results never borrow a known graveyard card's identity");
        cursor.Clear(); feedback.Observe(cursor.Observe(null, before), 4);
        var exile = after with { Activity = after.Activity.Select(a => a with { Impact = a.Impact! with { ToZone = "Exile" } }).ToImmutableArray() };
        feedback.Observe(cursor.Observe(before, exile), 5);
        check(feedback.Cues.Count == 0, "A replacement sending cards to exile is not painted as a library-to-graveyard mill");
        cursor.Clear(); feedback.Observe(cursor.Observe(null, before), 5.1);
        string returnedId = after.Players[2].Zone("Graveyard").Cards[0].VisualId;
        var returned = after with { Activity = [.. after.Activity,
            new(4, after.Turn, after.PhaseKey, "moved", 2, "Left graveyard", returnedId, null) {
                Impact = new("zone", 1, returnedId, FromZone: "Graveyard", ToZone: "Exile") },
            new(5, after.Turn, after.PhaseKey, "moved", 2, "Returned to graveyard", returnedId, null) {
                Impact = new("zone", 1, returnedId, FromZone: "Exile", ToZone: "Graveyard") }] };
        feedback.Observe(cursor.Observe(before, returned), 5.2);
        check(feedback.Cues.Count == 2 && feedback.Cues.All(cue => cue.CardId != returnedId),
            "A same-poll public zone round trip cannot replay an earlier mill against a different graveyard occurrence");
        var gap = Milled(after, 0, 1, 501);
        gap = gap with { Activity = [gap.Activity.Last()] };
        feedback.Observe(cursor.Observe(returned, gap), 5.3);
        check(feedback.Cues.Count == 1 && feedback.Cues[0].ActivityId == 501,
            "A lost public-history prefix revokes old flights while retaining the newly reported typed mill");
        cursor.Clear(); feedback.Observe(cursor.Observe(null, before), 6);
        var many = Milled(before, 0, 100); feedback.Observe(cursor.Observe(before, many), 7);
        check(feedback.Cues.Count == 100 && feedback.Cues.Max(cue => cue.Started) - feedback.Cues.Min(cue => cue.Started) <= MillFeedback.MaximumStaggerSeconds + .00001,
            "A hundred-card mill preserves all hundred public identities while bounding the entire stagger instead of adding one animation delay per card");
        feedback.Observe(cursor.Observe(many, many), 10);
        check(feedback.Cues.Count == 0, "A whole-library mill finishes its bounded visual stream without extending the event lifetime");
        var lifecycle = new MatchPresentationLifecycle();
        lifecycle.Observe(null, before, 0, BoardView.Identity); lifecycle.Observe(before, after, 1, BoardView.Identity);
        check(lifecycle.Mills.Count == 3, "The shipping presentation lifecycle consumes actual public mill events");
        lifecycle.Observe(after, after with { ViewerId = 1 }, 1.1, BoardView.Identity);
        check(lifecycle.Mills.Count == 0, "Changing viewers revokes all prior-seat mill identities before composition");
        lifecycle.Observe(null, before, 2, BoardView.Identity); lifecycle.Observe(before, after, 3, BoardView.Identity);
        lifecycle.Observe(after, after, 3.1, BoardView.Identity, restored: true);
        check(lifecycle.Mills.Count == 0, "Restoring a projection clears historical mill travel just like other transient feedback");
    }

    internal static void RunPresentation(string profile, Action<bool, string> check)
    {
        foreach (bool reduced in new[] { false, true }) foreach (int seats in new[] { 4, 6 }) foreach (var size in new[] { new Microsoft.Xna.Framework.Point(1000,740), new Microsoft.Xna.Framework.Point(1540,980) }) {
            string directory = Path.Combine(profile, $"milling-{seats}-{reduced}-{size.X}"); Directory.CreateDirectory(directory);
            new PlayPreferences { Automatic = false, ReducedMotion = reduced, Sounds = false, TextScale = 1.3f }.Save(directory);
            var before = Before(seats); var engine = new InteractionScenarioEngine(); engine.Present(before);
            using var run = new PresentationRun(TestTableServices.For(engine), directory, engine.State, size);
            run.EnableLiveTableStudy();
            void Tick(double elapsed = .016) => run.Tick(TimeSpan.FromSeconds(elapsed), new(-100, -100, 0,
                ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released));
            Tick(); Tick();
            check(run.View.MillFlights.Count == 0, "The initial table has no invented mill animation");
            var after = before;
            for (int owner = 0; owner < seats; owner++) after = Milled(after, owner, 3, 1 + owner * 3);
            engine.Present(after); run.View.Accept(engine.State); Tick(); Tick(.4);
            var flights = run.View.MillFlights.ToArray();
            check(flights.Length == seats * 3 && flights.All(flight => flight.Display.Center != flight.Origin.Center)
                && flights.All(flight => reduced ? flight.Display == flight.Destination : flight.Display.Elevation > 0),
                $"The production {seats}-seat {(reduced ? "reduced-motion" : "animated")} composition shows every card at its current graveyard or travelling above its owner's physical piles");
            check(engine.Replies.Count == 0 && flights.All(flight => {
                var hits = run.Frame.Hits.Where(hit => hit.Card?.VisualId == flight.Card.VisualId).ToArray();
                return hits.Length <= 1 && hits.All(hit => hit.Zone == "Graveyard");
            }),
                "Mill result portraits neither send commands nor manufacture playable card hits");
            var hidden = after with { Players = after.Players.Select(p => p with { Zones = p.Zones.Select(zone => zone.Name != "Graveyard" ? zone
                : zone with { Cards = zone.Cards.Select(card => card with { FaceDown = true, Name = "Concealed" }).ToImmutableArray() }).ToImmutableArray() }).ToImmutableArray() };
            engine.Present(hidden); run.View.Accept(engine.State); Tick();
            check(run.View.MillFlights.Count == 0, "The actual painter revokes a concealed destination before another face can be drawn");
        }
    }
}
