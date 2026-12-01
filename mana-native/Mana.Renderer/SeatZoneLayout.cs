using Mana.Contracts;
using Microsoft.Xna.Framework;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Mana.Renderer;

/// <summary>A player's personal cards sit outside the cloth in its physical frame. These
/// are presentation placements, not card ownership or zone-access permissions.</summary>
public sealed class SeatZoneLayout
{
    public int PlayerId { get; }
    public Rectangle Placement { get; }
    public Rectangle CommandName { get; }
    public Rectangle CommandQuantity { get; }
    public Rectangle CommandLabel => Rectangle.Union(CommandName, CommandQuantity);
    public Rectangle CommandActions => CommandLabel;
    public IReadOnlyList<SceneCard> Commanders { get; }
    public IReadOnlyList<PilePlan> Piles { get; }

    internal SeatZoneLayout(Player player, TableSeatFrame frame, Vector2 hero)
    {
        PlayerId = player.Id;
        bool near = frame.LocalApron;
        // The near seat keeps its life counter centered above the held hand.
        // Its personal row sits alongside the mat, facing the same player.
        Placement = frame.Project(near ? new(-324, 210, 318, 68)
            : frame.IsSide ? new(frame.QuarterTurns == 1 ? 280 : -124, 292, 356, 158) : PlayerPlaymat.PersonalArea);
        Vector2 Point(Vector2 local) => frame.Project(local);
        Pose Face(Vector2 local, Vector2 size) => TableSurfaceProjection.Project(
            new Pose(Point(local), size, frame.Facing));
        Rectangle Caption(Vector2 local, int width, int height)
        {
            var center = TableSurfaceProjection.Project(Point(local));
            return new((int)MathF.Round(center.X - width / 2f), (int)MathF.Round(center.Y - height / 2f), width, height);
        }

        var leaders = player.Zone("Command").Cards.Take(2).ToArray();
        Commanders = Array.AsReadOnly(leaders.Select((card, index) => SceneCard.Create(card,
            Face(near ? new(leaders.Length == 1 ? -64 : -90 + index * 52, 244)
                : frame.IsSide ? new(SideSlot(frame, leaders.Length == 1 ? .5f : index), 336)
                : new(leaders.Length == 1 ? 70 : 44 + index * 52, frame.IsFar ? 364 : 342), new(48, 67)),
            "Command", player.Id, index, hero) with { TableAnchored = true }).ToArray());
        if (near) {
            var center = Face(new(-64, 244), new(48, 67));
            CommandName = new((int)MathF.Round(center.Center.X) - 62, center.Bounds.Bottom + 3, 68, 19);
            CommandQuantity = new(CommandName.Right, CommandName.Y, 56, 19);
        } else if (frame.IsSide) {
            var top = Face(new(SideSlot(frame, 0), 336), new(48, 67));
            var label = new Rectangle((int)top.Center.X - 34, top.Bounds.Top - 44, 68, 40);
            CommandName = new(label.X, label.Y, label.Width, label.Height / 2);
            CommandQuantity = new(label.X, CommandName.Bottom, label.Width, label.Height / 2);
        } else {
            var far = Face(new(70, 364), new(48, 67));
            var label = frame.IsFar ? new Rectangle((int)far.Center.X - 62, far.Bounds.Bottom + 2, 124, 20)
                : Caption(new(70, 408), 124, 20);
            CommandName = new(label.X, label.Y, 68, label.Height);
            CommandQuantity = new(CommandName.Right, label.Y, 56, label.Height);
        }
        Piles = PreparePiles(frame);
    }

    private static float SideSlot(TableSeatFrame frame, float index) => frame.QuarterTurns == 1 ? 320 + index * 72 : 192 - index * 72;

    internal static IReadOnlyList<PilePlan> PreparePiles(TableSeatFrame frame)
    {
        bool near = frame.LocalApron;
        return Array.AsReadOnly(new[] { "Library", "Graveyard", "Exile" }.Select((zone, index) => {
            var pose = TableSurfaceProjection.Project(new Pose(frame.Project(
                near ? new(-304 + index * 72, 244)
                    : frame.IsSide ? new(SideSlot(frame, 2 + index), 320)
                    : new Vector2(222 + index * 104, frame.IsFar ? 364 : 342)), new(39, 55), frame.Facing));
            var bounds = pose.Bounds;
            // Captions stay upright on the outward side of the actual card.
            // Far piles also reserve their maximum visible layer thickness.
            var label = frame.QuarterTurns switch {
                1 => new Rectangle((int)pose.Center.X - 34, bounds.Top - 22, 68, 19),
                2 => new Rectangle((int)pose.Center.X - 34, bounds.Bottom + 2, 68, 19),
                3 => new Rectangle((int)pose.Center.X - 34, bounds.Top - 22, 68, 19),
                _ => new Rectangle((int)pose.Center.X - 34, bounds.Bottom + 3, 68, 19)
            };
            return new PilePlan(zone, pose, true) {
                TableAnchored = true,
                Caption = label
            };
        }).ToArray());
    }
}
