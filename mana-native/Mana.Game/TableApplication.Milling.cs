using Mana.Renderer;

namespace Mana.Table;

internal sealed partial class TableApplication
{
    private readonly List<MillFlight> millFlights = [];

    private void DrawMilledCards()
    {
        millFlights.Clear();
        foreach (var cue in matchPresentation.Mills.OrderByDescending(cue => cue.Started)) {
            double age = now - cue.Started;
            if (age < 0 || age >= MillFeedback.Duration || MillFeedback.CurrentCard(match!, cue) is not { } card) continue;
            var owner = match!.Players.First(player => player.Id == cue.PlayerId);
            var library = ZonePile(owner.Id, "Library");
            var graveyard = ZonePile(owner.Id, "Graveyard");
            if (library == null || graveyard == null) continue;
            var origin = DisplayPileGeometry(library, owner.Zone("Library").Count).Top;
            var destination = DisplayPileGeometry(graveyard, owner.Zone("Graveyard").Count).Top;
            var pose = MillFeedback.TravelPose(origin, destination, age, preferences.ReducedMotion);
            float opacity = (float)Math.Clamp((MillFeedback.Duration - age) / MillFeedback.HoldSeconds, 0, 1);
            millFlights.Add(new(cue, card, origin, destination, pose, opacity));
            // These are result portraits, not action surfaces or cached library
            // occurrences. Current graveyard visibility supplies the entire face.
            PaintCard(card, pose, false, false, false, opacity);
            canvas.CardFrame(pose, Gold * (.8f * opacity), 2);
        }
    }
}
