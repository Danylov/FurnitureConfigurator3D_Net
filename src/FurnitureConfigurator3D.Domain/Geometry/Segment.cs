// Purpose: a room wall as a line segment on the floor: its direction, horizontal normal,
// the parameter t of a point's projection onto the wall line (0 at the start, 1 at the end;
// for a floor wall the point's height does not affect t), the closest point on the segment
// and the 3D distance to it.
// Usage:
//   Logic: Scene stores the walls (its constructor creates four segments around the room);
//          WallSnapper uses Normal, ProjectionParameter and ClosestPoint to snap objects to a wall.
//   Api: not used directly; LayoutService gets the walls by creating Scene(roomWidth, roomDepth, ...).
//   Tests: SegmentTests (DistanceTo and Direction are checked here; Direction is also used by Normal).

namespace FurnitureConfigurator3D.Domain.Geometry;

/// <summary>Immutable line segment between two points, used to describe walls.</summary>
// a and b are the coordinates of the segment's ends: the start and the end of the wall on the floor (Y = 0).
// For example, the room's first wall goes from a = (0, 0, 0) to b = (roomWidth, 0, 0).
public readonly struct Segment(Vec3 a, Vec3 b)
{
    // Unit vector from a to b along the wall; Zero for a degenerate segment (a == b).
    public Vec3 Direction => (b - a).Normalized();

    // Horizontal unit vector perpendicular to the wall (Direction turned around the Y axis).
    // It points to one side of the wall; WallSnapper flips it towards the object. Zero for a degenerate segment.
    public Vec3 Normal => Vec3.Cross(Vec3.UnitY, Direction);

    // Where the projection of p falls on the wall line: 0 at a, 1 at b, between them inside the segment,
    // below 0 or above 1 outside it (not clamped). WallSnapper skips walls the object is not in front of.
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

    // Point of the segment nearest to p (the projection clamped to the segment's ends).
    // WallSnapper measures the object's distance to the wall from this point.
    public Vec3 ClosestPoint(Vec3 p)
    {
        float t = Math.Clamp(ProjectionParameter(p), 0f, 1f);
        return a + ((b - a) * t);
    }

    // 3D distance from p to the segment (to ClosestPoint); the height of p is included. Used only in tests.
    public float DistanceTo(Vec3 p)
    {
        return Vec3.Distance(p, ClosestPoint(p));
    }
}
