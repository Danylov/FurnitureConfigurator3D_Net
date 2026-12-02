using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Objects;

namespace FurnitureConfigurator3D.Domain.Collision;

/// <summary>Pushes a moved object out of the solid objects it overlaps.</summary>
public static class CollisionResolver
{
    private const int MaxPasses = 4;

    // Returns true if the object was shifted at least once.
    public static bool Resolve(MovableObject moving, IEnumerable<MovableObject> others)
    {
        if (!moving.IsSolid)
        {
            return false;
        }

        List<MovableObject> otherList = others.ToList();
        bool shiftedAny = false;

        for (int pass = 0; pass < MaxPasses; pass++)
        {
            bool shiftedInPass = false;

            foreach (MovableObject other in otherList)
            {
                if (ReferenceEquals(other, moving) || !other.IsSolid)
                {
                    continue;
                }

                Aabb a = moving.GetAabb();
                Aabb b = other.GetAabb();
                if (!Aabb.Intersects(a, b))
                {
                    continue;
                }

                float overlapX = MathF.Min(a.Max.X, b.Max.X) - MathF.Max(a.Min.X, b.Min.X);
                float overlapZ = MathF.Min(a.Max.Z, b.Max.Z) - MathF.Max(a.Min.Z, b.Min.Z);
                Vec3 position = moving.Position;

                if (overlapX <= overlapZ)
                {
                    float direction = a.Center.X >= b.Center.X ? 1f : -1f;
                    moving.MoveTo(new Vec3(position.X + (direction * overlapX), position.Y, position.Z));
                }
                else
                {
                    float direction = a.Center.Z >= b.Center.Z ? 1f : -1f;
                    moving.MoveTo(new Vec3(position.X, position.Y, position.Z + (direction * overlapZ)));
                }

                shiftedInPass = true;
                shiftedAny = true;
            }

            if (!shiftedInPass)
            {
                break;
            }
        }

        return shiftedAny;
    }
}
