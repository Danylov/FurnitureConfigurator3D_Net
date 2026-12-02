using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Geometry;

public sealed class Matrix3Tests
{
    // Turning the X axis by +90° around Y gives -Z (the project's rotation convention).
    [Fact]
    public void RotationY_HalfPiAppliedToUnitX_ReturnsNegativeUnitZ()
    {
        Vec3 result = Matrix3.RotationY(MathF.PI / 2f) * new Vec3(1f, 0f, 0f);

        VectorAssert.Equal(new Vec3(0f, 0f, -1f), result);
    }

    // Turning the Z axis by +90° around Y gives +X: the "front" of an object rotated by 90° looks along X.
    [Fact]
    public void RotationY_HalfPiAppliedToUnitZ_ReturnsUnitX()
    {
        Vec3 result = Matrix3.RotationY(MathF.PI / 2f) * new Vec3(0f, 0f, 1f);

        VectorAssert.Equal(new Vec3(1f, 0f, 0f), result);
    }

    // The transposed rotation matrix undoes the rotation: rotating by 0.7 rad and back returns the original vector.
    [Fact]
    public void Transposed_RotationAppliedAfterRotation_ReturnsOriginalVector()
    {
        Matrix3 rotation = Matrix3.RotationY(0.7f);
        Vec3 v = new(1f, 2f, 3f);

        Vec3 result = rotation.Transposed() * (rotation * v);

        VectorAssert.Equal(v, result);
    }

    // Multiplying by the identity matrix does not change the vector.
    [Fact]
    public void Multiply_IdentityMatrix_ReturnsSameVector()
    {
        Vec3 v = new(1f, 2f, 3f);

        Vec3 result = Matrix3.Identity * v;

        VectorAssert.Equal(v, result);
    }
}
