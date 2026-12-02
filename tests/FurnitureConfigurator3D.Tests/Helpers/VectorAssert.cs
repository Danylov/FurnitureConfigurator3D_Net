using FurnitureConfigurator3D.Domain.Geometry;

namespace FurnitureConfigurator3D.Tests.Helpers;

public static class VectorAssert
{
    // Asserts that two vectors are equal within the tolerance (each component), printing both vectors on failure.
    public static void Equal(Vec3 expected, Vec3 actual, float tolerance = 1e-4f)
    {
        Assert.True(expected.ApproxEquals(actual, tolerance), $"Expected {expected}, actual {actual}");
    }
}
