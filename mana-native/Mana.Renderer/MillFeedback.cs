using Mana.Contracts;
using Microsoft.Xna.Framework;

namespace Mana.Renderer;

public sealed record MillCue(long ActivityId, string CardId, int PlayerId, double Started);
public sealed record MillFlight(MillCue Cue, Card Card, Pose Origin, Pose Destination, Pose Display, float Opacity);

/// <summary>
/// Committed, public library-to-graveyard moves. Retains identities, never library
/// faces; painting resolves each face from the current public graveyard again.
/// </summary>
public sealed class MillFeedback
{
    public const double TravelSeconds = .9, HoldSeconds = .3, MaximumStaggerSeconds = .9;
    public const double Duration = TravelSeconds + HoldSeconds;
    private const int Capacity = 512;
    private readonly List<MillCue> cues = [];
    public IReadOnlyList<MillCue> Cues => cues;
    public void Clear() => cues.Clear();

    public void Observe(PublicActivityBatch batch, double now)
    {
        if (batch.IsBaseline) { Clear(); return; }
        if (batch.HasHistoryGap) Clear();
        cues.RemoveAll(cue => now - cue.Started >= Duration || CurrentCard(batch.After, cue) == null);
        var added = new List<MillCue>();
        foreach (var entry in batch.Entries.OrderBy(entry => entry.Id)) {
            if (entry.Impact is not { Kind: "zone", FromZone: "Library", ToZone: "Graveyard", CardId: { Length: > 0 } id }) continue;
            // Use the destination's actual owner, not the effect's controller.
            var owners = batch.After.Players.Where(player => player.Zone("Graveyard").Cards
                .Any(card => card.VisualId == id && !card.FaceDown)).ToArray();
            if (owners.Length != 1) continue;
            var cue = new MillCue(entry.Id, id, owners[0].Id, now);
            if (CurrentCard(batch.After, cue) == null) continue;
            cues.RemoveAll(old => old.CardId == id);
            added.RemoveAll(old => old.CardId == id);
            added.Add(cue);
        }
        foreach (var owner in added.GroupBy(cue => cue.PlayerId)) {
            var ordered = owner.ToArray();
            double stagger = ordered.Length < 2 ? 0 : Math.Min(.18, MaximumStaggerSeconds / (ordered.Length - 1));
            for (int i = 0; i < ordered.Length; i++) cues.Add(ordered[i] with { Started = now + i * stagger });
        }
        if (cues.Count > Capacity) cues.RemoveRange(0, cues.Count - Capacity);
    }

    public static Card? CurrentCard(GameSnapshot state, MillCue cue)
    {
        // A later zone transition revokes this occurrence even if the same
        // visual identity subsequently returns to the public graveyard.
        if (state.Activity.Any(entry => entry.Id > cue.ActivityId && entry.Impact is { Kind: "zone" } impact && impact.CardId == cue.CardId)) return null;
        return state.Players.FirstOrDefault(player => player.Id == cue.PlayerId)?.Zone("Graveyard").Cards
            .FirstOrDefault(card => card.VisualId == cue.CardId && !card.FaceDown);
    }

    public static Pose TravelPose(Pose library, Pose graveyard, double elapsed, bool reducedMotion)
    {
        if (reducedMotion) return graveyard;
        float t = Math.Clamp((float)(elapsed / TravelSeconds), 0, 1);
        float ease = t * t * (3 - 2 * t), arc = MathF.Sin(t * MathF.PI);
        return new(Vector2.Lerp(library.Center, graveyard.Center, ease) - new Vector2(0, 76 * arc),
            Vector2.Lerp(library.Size, graveyard.Size, ease) * (1 + .9f * arc),
            library.Angle + MathHelper.WrapAngle(graveyard.Angle - library.Angle) * ease,
            MathHelper.Lerp(library.Tilt, graveyard.Tilt, ease), MathHelper.Lerp(library.Perspective, graveyard.Perspective, ease),
            MathHelper.Lerp(library.Shear, graveyard.Shear, ease), 76 * arc);
    }
}
