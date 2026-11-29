using FurnitureConfigurator3D.Core.Geometry;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Geometry;

public sealed class Matrix3Tests
{
    [Fact]
    public void RotationY_HalfPiAppliedToUnitX_ReturnsNegativeUnitZ()
    {
        Vec3 result = Matrix3.RotationY(MathF.PI / 2f) * new Vec3(1f, 0f, 0f);

        VectorAssert.Equal(new Vec3(0f, 0f, -1f), result);
    }

    [Fact]
    public void RotationY_HalfPiAppliedToUnitZ_ReturnsUnitX()
    {
        Vec3 result = Matrix3.RotationY(MathF.PI / 2f) * new Vec3(0f, 0f, 1f);

        VectorAssert.Equal(new Vec3(1f, 0f, 0f), result);
    }

    [Fact]
    public void Transposed_RotationAppliedAfterRotation_ReturnsOriginalVector()
    {
        Matrix3 rotation = Matrix3.RotationY(0.7f);
        Vec3 v = new(1f, 2f, 3f);

        Vec3 result = rotation.Transposed() * (rotation * v);

        VectorAssert.Equal(v, result);
    }

    [Fact]
    public void Multiply_IdentityMatrix_ReturnsSameVector()
    {
        Vec3 v = new(1f, 2f, 3f);

        Vec3 result = Matrix3.Identity * v;

        VectorAssert.Equal(v, result);
    }
}
