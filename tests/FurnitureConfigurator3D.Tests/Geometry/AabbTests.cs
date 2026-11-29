using FurnitureConfigurator3D.Core.Geometry;

namespace FurnitureConfigurator3D.Tests.Geometry;

public sealed class AabbTests
{
    private static readonly Aabb Box = new(new Vec3(0f, 0f, 0f), new Vec3(2f, 2f, 2f));

    [Fact]
    public void Intersects_OverlappingBoxes_ReturnsTrue()
    {
        Aabb other = new(new Vec3(1f, 1f, 1f), new Vec3(3f, 3f, 3f));

        Assert.True(Aabb.Intersects(Box, other));
    }

    [Fact]
    public void Intersects_TouchingBoxes_ReturnsFalse()
    {
        Aabb other = new(new Vec3(2f, 0f, 0f), new Vec3(3f, 2f, 2f));

        Assert.False(Aabb.Intersects(Box, other));
    }
}
