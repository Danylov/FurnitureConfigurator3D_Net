// Purpose: AABB (axis-aligned bounding box) is the smallest box with faces parallel to the X, Y and Z axes
// that fully contains an object. "Smallest" holds only among axis-aligned boxes: for an object rotated
// by, say, 45° a box rotated together with it (OBB, oriented bounding box) has a smaller volume.
// AABB is used because the intersection test is very cheap: six comparisons.
//
// In this project every object is modeled as a box of Size with the center of its base at Position,
// and MovableObject.GetAabb builds the AABB from Position and Size only, ignoring RotationY:
//   - no rotation (0°) and 180°: the AABB matches the object's box exactly;
//   - ±90°: the box is still axis-aligned, but its width and depth are swapped, which GetAabb does not do,
//     so for objects with different width and depth (e.g. a 1.6 × 0.9 table) the AABB is wrong;
//   - any other angle: a correct AABB would have to grow to contain the rotated box; ours keeps its size,
//     so corners of the object may stick out of it.
// This simplification is listed in README, section Limitations.
//
// Usage: MovableObject.GetAabb creates it; CollisionResolver uses Intersects, Min, Max and Center
// to detect overlaps and push objects apart.

namespace FurnitureConfigurator3D.Domain.Geometry;

/// <summary>Axis-aligned bounding box given by its minimum and maximum corners.</summary>
public readonly struct Aabb(Vec3 min, Vec3 max)
{
    private const float Epsilon = 1e-5f;

    // Corner with the smallest X, Y and Z.
    public Vec3 Min { get; } = min;

    // Corner with the largest X, Y and Z.
    public Vec3 Max { get; } = max;

    // Center of the box: the middle between Min and Max.
    public Vec3 Center => (Min + Max) * 0.5f;

    // The boxes must overlap along all three axes; touching faces do not count as an intersection.
    public static bool Intersects(Aabb a, Aabb b)
    {
        return a.Max.X - b.Min.X > Epsilon && b.Max.X - a.Min.X > Epsilon
            && a.Max.Y - b.Min.Y > Epsilon && b.Max.Y - a.Min.Y > Epsilon
            && a.Max.Z - b.Min.Z > Epsilon && b.Max.Z - a.Min.Z > Epsilon;
    }
}
