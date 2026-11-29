using FurnitureConfigurator3D.Core.Geometry;

namespace FurnitureConfigurator3D.Tests.Helpers;

public static class VectorAssert
{
    public static void Equal(Vec3 expected, Vec3 actual, float tolerance = 1e-4f)
    {
        Assert.True(expected.ApproxEquals(actual, tolerance), $"Expected {expected}, actual {actual}");
    }
}
