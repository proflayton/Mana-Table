using System.Collections.Immutable;
using Mana.Contracts;
using Microsoft.Xna.Framework;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Mana.Renderer;

/// <summary>Existing board envelopes and fixed controls used to admit a view shift.</summary>
public static class TableViewGeometry
{
    // Overview depends only on configured furniture. Card counts and live
    // characteristics cannot reframe the table while somebody is playing.
    public static BoardView Overview(TableScene scene) => Overview(scene.Seats.Count);
    public static BoardView Overview(int players)
    {
        if (players <= 4) return BoardView.Identity;
        var table = TableSeatFrame.Tabletop(players);
        // Frame the same physical corners that paint the tabletop. A surface
        // pose's conservative envelope grows excessively over a deep table.
        var corners = new[] { new Vector2(table.Left, table.Top), new Vector2(table.Right, table.Top),
            new Vector2(table.Right, table.Bottom), new Vector2(table.Left, table.Bottom) }.Select(TableSurfaceProjection.Project).ToArray();
        int left = (int)MathF.Floor(corners.Min(point => point.X)), top = (int)MathF.Floor(corners.Min(point => point.Y));
        var bounds = new Rectangle(left, top, (int)MathF.Ceiling(corners.Max(point => point.X)) - left,
            (int)MathF.Ceiling(corners.Max(point => point.Y)) - top);
        return BoardView.Frame(bounds, new Rectangle(34, 206, 1532, 520), 1);
    }

    private static IEnumerable<Rectangle> ZoneFootprints(SeatGeometry geometry)
    {
        foreach (var pile in geometry.Piles.Where(pile => pile.TableAnchored))
            yield return PileGeometry.Create(pile, 100).Reservation;
        foreach (var card in geometry.Commanders.Where(card => card.TableAnchored)) {
            yield return (card.Pose with { Size = card.Pose.Size + new Vector2(13) }).Bounds;
            var body = new CardPaintGeometry(card.Pose);
            yield return body.Backing.Bounds;
            yield return body.Shadow.Bounds;
        }
        if (geometry.ZoneStation is { } station) yield return station.CommandLabel;
    }

    public static Rectangle PlayerSetupBounds(SeatGeometry geometry)
    {
        var bounds = geometry.PlaymatBounds ?? Rectangle.Empty;
        foreach (var zone in ZoneFootprints(geometry)) bounds = bounds.IsEmpty ? zone : Rectangle.Union(bounds, zone);
        return bounds;
    }

    public static IReadOnlyList<Rectangle> BoardFootprints(TableScene scene)
    {
        var bounds = new List<Rectangle>();
        foreach (var seat in scene.Seats) {
            bounds.AddRange(ZoneFootprints(seat.Geometry));
            foreach (var cluster in seat.Battlefield) {
                var copies = new List<SceneCard>();
                foreach (var card in cluster.Cards) {
                    copies.Add(card);
                    if (!card.GroupFront) continue;
                    bounds.AddRange(RoleLaneAvoidance.Footprints(copies, seat.Index, null));
                    copies.Clear();
                }
                if (copies.Count > 0) bounds.AddRange(RoleLaneAvoidance.Footprints(copies, seat.Index, null));
            }
        }
        return bounds.AsReadOnly();
    }

    public static IReadOnlyList<Rectangle> FixedReservations(GameSnapshot state, TableScene scene, bool includeDecisionDock = true)
    {
        // A scene contains every registered seat. Keep the join explicit so
        // fixed reservations use the exact geometry that painting consumes.
        var visible = state with { Players = state.Players.Where(player => scene.Seats.Any(seat => seat.PlayerId == player.Id)).ToImmutableArray() };
        var geometry = visible.Players.Select(player => scene.Seat(player.Id).Geometry).ToArray();
        return Array.AsReadOnly(BattlefieldLayoutContext.ReserveObjects(visible, geometry, includeDecisionDock, includeTableAnchored: false)
            .Concat(new[] { new Rectangle(0, 0, 1600, 54), new Rectangle(244, 778, 970, 122) })
            .Concat(scene.PlayAccess.Bounds.IsEmpty ? [] : new[] { scene.PlayAccess.Bounds }).ToArray());
    }
}
