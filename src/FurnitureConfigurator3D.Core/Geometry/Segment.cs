// Purpose: a room wall as a line segment on the floor: its direction, horizontal normal,
// the parameter t of a point's projection onto the wall line (0 at the start, 1 at the end;
// for a floor wall the point's height does not affect t), the closest point on the segment
// and the 3D distance to it.
// Usage:
//   Core: Scene stores the walls (its constructor creates four segments around the room);
//         WallSnapper uses Normal, ProjectionParameter and ClosestPoint to snap objects to a wall.
//   Api: not used directly; LayoutService gets the walls by creating Scene(roomWidth, roomDepth, ...).
//   Tests: SegmentTests (DistanceTo and Direction are checked here; Direction is also used by Normal).

namespace FurnitureConfigurator3D.Core.Geometry;

/// <summary>Immutable line segment between two points, used to describe walls.</summary>
public readonly struct Segment(Vec3 a, Vec3 b)
{
    public Vec3 Direction => (b - a).Normalized();

    public Vec3 Normal => Vec3.Cross(Vec3.UnitY, Direction);

    public float ProjectionParameter(Vec3 p)
    {
        Vec3 ab = b - a;
        float lengthSquared = ab.LengthSquared;
        if (lengthSquared < 1e-12f)
        {
            return 0f;
        }

        return Vec3.Dot(p - a, ab) / lengthSquared;
    }

    public Vec3 ClosestPoint(Vec3 p)
    {
        float t = Math.Clamp(ProjectionParameter(p), 0f, 1f);
        return a + ((b - a) * t);
    }

    public float DistanceTo(Vec3 p)
    {
        return Vec3.Distance(p, ClosestPoint(p));
    }
}
