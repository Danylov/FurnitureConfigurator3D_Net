using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Objects;

namespace FurnitureConfigurator3D.Domain.Snapping;

/// <summary>Pushes an object flush against the nearest wall and turns its back to the wall.</summary>
public sealed class WallSnapper
{
    private readonly float _threshold;

    public WallSnapper(float threshold)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(threshold);

        _threshold = threshold;
    }

    public SnapResult TrySnap(MovableObject obj, IReadOnlyList<Segment> walls)
    {
        if (!obj.SnapsToWall)
        {
            return new SnapResult(false, -1, 0f);
        }

        int bestIndex = -1;
        float bestGap = 0f;
        Vec3 bestNormal = Vec3.Zero;

        for (int i = 0; i < walls.Count; i++)
        {
            Segment wall = walls[i];
            Vec3 normal = wall.Normal;
            if (normal == Vec3.Zero)
            {
                continue;
            }

            float pp = wall.ProjectionParameter(obj.Position);
            if (pp is < 0f or > 1f)
            {
                continue;
            }

            Vec3 closest = wall.ClosestPoint(obj.Position);
            Vec3 toObj = new(obj.Position.X - closest.X, 0f, obj.Position.Z - closest.Z);

            // Normal pointing towards the object.
            float side = Vec3.Dot(normal, toObj) >= 0f ? 1f : -1f;
            Vec3 n = normal * side;

            float distance = Vec3.Dot(n, toObj);
            float halfExtent = 0.5f * ((MathF.Abs(n.X) * obj.Size.X) + (MathF.Abs(n.Z) * obj.Size.Z));
            float gap = distance - halfExtent;

            // A negative gap means the object goes into the wall. On equal gaps the wall with the smaller index wins.
            if (gap <= _threshold && (bestIndex < 0 || gap < bestGap))
            {
                bestIndex = i;
                bestGap = gap;
                bestNormal = n;
            }
        }

        if (bestIndex < 0)
        {
            return new SnapResult(false, -1, 0f);
        }

        Vec3 position = obj.Position;
        obj.MoveTo(new Vec3(position.X - (bestNormal.X * bestGap), position.Y, position.Z - (bestNormal.Z * bestGap)));

        // Back side to the wall: the object's "front" matches the normal pointing into the room.
        obj.Rotate(MathF.Atan2(bestNormal.X, bestNormal.Z));

        return new SnapResult(true, bestIndex, bestGap);
    }
}
