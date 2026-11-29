using FurnitureConfigurator3D.Core.Geometry;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Geometry;

public sealed class Vec3Tests
{
    private const float Tolerance = 1e-4f;

    [Fact]
    public void Dot_TwoVectors_ReturnsSumOfComponentProducts()
    {
        float result = Vec3.Dot(new Vec3(1f, 2f, 3f), new Vec3(4f, 5f, 6f));

        Assert.Equal(32f, result, Tolerance);
    }

    [Fact]
    public void Cross_UnitXByUnitY_ReturnsUnitZ()
    {
        Vec3 result = Vec3.Cross(Vec3.UnitX, Vec3.UnitY);

        VectorAssert.Equal(Vec3.UnitZ, result);
    }

    [Fact]
    public void Cross_UnitYByUnitX_ReturnsNegativeUnitZ()
    {
        Vec3 result = Vec3.Cross(Vec3.UnitY, Vec3.UnitX);

        VectorAssert.Equal(-Vec3.UnitZ, result);
    }

    [Fact]
    public void Length_Vector340_ReturnsFive()
    {
        float result = new Vec3(3f, 4f, 0f).Length;

        Assert.Equal(5f, result, Tolerance);
    }

    [Fact]
    public void Distance_OriginToVector122_ReturnsThree()
    {
        float result = Vec3.Distance(new Vec3(0f, 0f, 0f), new Vec3(1f, 2f, 2f));

        Assert.Equal(3f, result, Tolerance);
    }

    [Fact]
    public void Normalized_VectorAlongZ_ReturnsUnitZ()
    {
        Vec3 result = new Vec3(0f, 0f, 5f).Normalized();

        VectorAssert.Equal(new Vec3(0f, 0f, 1f), result);
    }

    [Fact]
    public void Normalized_ZeroVector_ReturnsZeroWithoutException()
    {
        Vec3 result = Vec3.Zero.Normalized();

        VectorAssert.Equal(Vec3.Zero, result);
    }

    [Fact]
    public void OperatorPlus_TwoVectors_ReturnsComponentWiseSum()
    {
        Vec3 result = new Vec3(1f, 2f, 3f) + new Vec3(4f, 5f, 6f);

        VectorAssert.Equal(new Vec3(5f, 7f, 9f), result);
    }

    [Fact]
    public void OperatorMultiply_VectorByScalar_ReturnsScaledVector()
    {
        Vec3 result = new Vec3(1f, 2f, 3f) * 2f;

        VectorAssert.Equal(new Vec3(2f, 4f, 6f), result);
    }

    [Fact]
    public void OperatorMultiply_ScalarByVector_ReturnsScaledVector()
    {
        Vec3 result = 2f * new Vec3(1f, 2f, 3f);

        VectorAssert.Equal(new Vec3(2f, 4f, 6f), result);
    }

    [Fact]
    public void OperatorUnaryMinus_Vector_ReturnsNegatedVector()
    {
        Vec3 result = -new Vec3(1f, -2f, 3f);

        VectorAssert.Equal(new Vec3(-1f, 2f, -3f), result);
    }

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
