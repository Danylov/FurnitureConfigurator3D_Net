using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Geometry;

public sealed class Vec3Tests
{
    private const float Tolerance = 1e-4f;

    // Dot product (1,2,3)·(4,5,6) = 4 + 10 + 18 = 32.
    [Fact]
    public void Dot_TwoVectors_ReturnsSumOfComponentProducts()
    {
        float result = Vec3.Dot(new Vec3(1f, 2f, 3f), new Vec3(4f, 5f, 6f));

        Assert.Equal(32f, result, Tolerance);
    }

    // Cross product X × Y = Z (right-handed axes).
    [Fact]
    public void Cross_UnitXByUnitY_ReturnsUnitZ()
    {
        Vec3 result = Vec3.Cross(Vec3.UnitX, Vec3.UnitY);

        VectorAssert.Equal(Vec3.UnitZ, result);
    }

    // Swapping the operands flips the result: Y × X = -Z.
    [Fact]
    public void Cross_UnitYByUnitX_ReturnsNegativeUnitZ()
    {
        Vec3 result = Vec3.Cross(Vec3.UnitY, Vec3.UnitX);

        VectorAssert.Equal(-Vec3.UnitZ, result);
    }

    // Length of (3,4,0) is 5 (the 3-4-5 right triangle).
    [Fact]
    public void Length_Vector340_ReturnsFive()
    {
        float result = new Vec3(3f, 4f, 0f).Length;

        Assert.Equal(5f, result, Tolerance);
    }

    // Distance from the origin to (1,2,2) is √(1 + 4 + 4) = 3.
    [Fact]
    public void Distance_OriginToVector122_ReturnsThree()
    {
        float result = Vec3.Distance(new Vec3(0f, 0f, 0f), new Vec3(1f, 2f, 2f));

        Assert.Equal(3f, result, Tolerance);
    }

    // Normalizing (0,0,5) keeps the direction and makes the length 1: (0,0,1).
    [Fact]
    public void Normalized_VectorAlongZ_ReturnsUnitZ()
    {
        Vec3 result = new Vec3(0f, 0f, 5f).Normalized();

        VectorAssert.Equal(new Vec3(0f, 0f, 1f), result);
    }

    // The zero vector has no direction: Normalized returns Zero instead of dividing by zero.
    [Fact]
    public void Normalized_ZeroVector_ReturnsZeroWithoutException()
    {
        Vec3 result = Vec3.Zero.Normalized();

        VectorAssert.Equal(Vec3.Zero, result);
    }

    // Vectors are added component by component: (1,2,3) + (4,5,6) = (5,7,9).
    [Fact]
    public void OperatorPlus_TwoVectors_ReturnsComponentWiseSum()
    {
        Vec3 result = new Vec3(1f, 2f, 3f) + new Vec3(4f, 5f, 6f);

        VectorAssert.Equal(new Vec3(5f, 7f, 9f), result);
    }

    // Vector times number scales every component: (1,2,3) * 2 = (2,4,6).
    [Fact]
    public void OperatorMultiply_VectorByScalar_ReturnsScaledVector()
    {
        Vec3 result = new Vec3(1f, 2f, 3f) * 2f;

        VectorAssert.Equal(new Vec3(2f, 4f, 6f), result);
    }

    // Number times vector gives the same result as vector times number: 2 * (1,2,3) = (2,4,6).
    [Fact]
    public void OperatorMultiply_ScalarByVector_ReturnsScaledVector()
    {
        Vec3 result = 2f * new Vec3(1f, 2f, 3f);

        VectorAssert.Equal(new Vec3(2f, 4f, 6f), result);
    }

    // Unary minus flips the sign of every component: -(1,-2,3) = (-1,2,-3).
    [Fact]
    public void OperatorUnaryMinus_Vector_ReturnsNegatedVector()
    {
        Vec3 result = -new Vec3(1f, -2f, 3f);

        VectorAssert.Equal(new Vec3(-1f, 2f, -3f), result);
    }

    // Vectors with equal components are equal by Equals, ==, != and have the same hash code.
    [Fact]
    public void Equals_SameComponents_ReturnsTrueAndSameHashCode()
    {
        Vec3 a = new(1f, 2f, 3f);
        Vec3 b = new(1f, 2f, 3f);

        Assert.True(a.Equals(b));
        Assert.True(a.Equals((object)b));
        Assert.True(a == b);
        Assert.False(a != b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    // Vectors that differ in one component are not equal by Equals, == and !=.
    [Fact]
    public void Equals_DifferentComponents_ReturnsFalse()
    {
        Vec3 a = new(1f, 2f, 3f);
        Vec3 b = new(1f, 2f, 4f);

        Assert.False(a.Equals(b));
        Assert.False(a == b);
        Assert.True(a != b);
    }
}
