// Purpose: the basic 3D point/vector type of the project (meters, Y axis up, floor is the XZ plane):
// arithmetic, Dot/Cross, length, distance, normalization and approximate comparison with tolerance 1e-4f.
// Usage: everywhere positions, sizes and directions are needed.
//   Logic: Matrix3 (rotation), Segment (walls: direction, normal, closest point; uses LengthSquared),
//          Aabb (Min/Max/Center), MovableObject (Position, Size), WallSnapper, CollisionResolver, Scene, MoveOutcome.
//   Api: MovableFactory (position and size from the database) and LayoutService (move target).
//   Tests: VectorAssert.Equal compares vectors via ApproxEquals.

using System.Globalization;

namespace FurnitureConfigurator3D.Domain.Geometry;

/// <summary>Immutable 3D vector with float components.</summary>
public readonly struct Vec3(float x, float y, float z) : IEquatable<Vec3>
{
    public float X { get; } = x;

    public float Y { get; } = y;

    public float Z { get; } = z;

    public static Vec3 Zero { get; } = new(0f, 0f, 0f);

    public static Vec3 UnitX { get; } = new(1f, 0f, 0f);

    public static Vec3 UnitY { get; } = new(0f, 1f, 0f);

    public static Vec3 UnitZ { get; } = new(0f, 0f, 1f);

    public float LengthSquared => (X * X) + (Y * Y) + (Z * Z);

    public float Length => MathF.Sqrt(LengthSquared);

    public Vec3 Normalized()
    {
        float lengthSquared = LengthSquared;
        if (lengthSquared < 1e-12f)
        {
            return Zero;
        }

        return this * (1f / MathF.Sqrt(lengthSquared));
    }

    public static float Dot(Vec3 a, Vec3 b)
    {
        return (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);
    }

    public static Vec3 Cross(Vec3 a, Vec3 b)
    {
        return new Vec3(
            (a.Y * b.Z) - (a.Z * b.Y),
            (a.Z * b.X) - (a.X * b.Z),
            (a.X * b.Y) - (a.Y * b.X));
    }

    public static float Distance(Vec3 a, Vec3 b)
    {
        return (a - b).Length;
    }

    public static Vec3 operator +(Vec3 a, Vec3 b)
    {
        return new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    }

    public static Vec3 operator -(Vec3 a, Vec3 b)
    {
        return new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    }

    public static Vec3 operator -(Vec3 v)
    {
        return new Vec3(-v.X, -v.Y, -v.Z);
    }

    public static Vec3 operator *(Vec3 v, float scalar)
    {
        return new Vec3(v.X * scalar, v.Y * scalar, v.Z * scalar);
    }

    public static Vec3 operator *(float scalar, Vec3 v)
    {
        return v * scalar;
    }

    public static bool operator ==(Vec3 left, Vec3 right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Vec3 left, Vec3 right)
    {
        return !left.Equals(right);
    }

    public bool ApproxEquals(Vec3 other, float tolerance = 1e-4f)
    {
        return MathF.Abs(X - other.X) <= tolerance
            && MathF.Abs(Y - other.Y) <= tolerance
            && MathF.Abs(Z - other.Z) <= tolerance;
    }

    public bool Equals(Vec3 other)
    {
        return X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vec3 other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z);
    }

    public override string ToString()
    {
        CultureInfo culture = CultureInfo.InvariantCulture;
        return $"({X.ToString("F3", culture)}, {Y.ToString("F3", culture)}, {Z.ToString("F3", culture)})";
    }
}
