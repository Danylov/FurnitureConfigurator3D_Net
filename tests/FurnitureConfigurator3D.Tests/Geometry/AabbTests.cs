using FurnitureConfigurator3D.Domain.Geometry;

namespace FurnitureConfigurator3D.Tests.Geometry;

public sealed class AabbTests
{
    private static readonly Aabb Box = new(new Vec3(0f, 0f, 0f), new Vec3(2f, 2f, 2f));

    // Boxes (0,0,0)-(2,2,2) and (1,1,1)-(3,3,3) overlap along all three axes: they intersect.
    [Fact]
    public void Intersects_OverlappingBoxes_ReturnsTrue()
    {
        Aabb other = new(new Vec3(1f, 1f, 1f), new Vec3(3f, 3f, 3f));

        Assert.True(Aabb.Intersects(Box, other));
    }

    // Boxes that only touch along the face X = 2 do not count as intersecting.
    [Fact]
    public void Intersects_TouchingBoxes_ReturnsFalse()
    {
        Aabb other = new(new Vec3(2f, 0f, 0f), new Vec3(3f, 2f, 2f));

        Assert.False(Aabb.Intersects(Box, other));
    }
}
