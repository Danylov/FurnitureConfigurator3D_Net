using FurnitureConfigurator3D.Core.Geometry;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Geometry;

public sealed class SegmentTests
{
    private const float Tolerance = 1e-4f;

    private static readonly Segment AlongX = new(new Vec3(0f, 0f, 0f), new Vec3(5f, 0f, 0f));

    private static readonly Segment Degenerate = new(new Vec3(1f, 0f, 1f), new Vec3(1f, 0f, 1f));

    [Fact]
    public void Direction_SegmentAlongX_ReturnsUnitX()
    {
        VectorAssert.Equal(new Vec3(1f, 0f, 0f), AlongX.Direction);
    }

    [Fact]
    public void Normal_SegmentAlongX_ReturnsNegativeUnitZ()
    {
        VectorAssert.Equal(new Vec3(0f, 0f, -1f), AlongX.Normal);
    }

    [Fact]
    public void ClosestPoint_PointAboveMiddle_ReturnsProjectionOnSegment()
    {
        Vec3 p = new(2f, 0f, 3f);

        VectorAssert.Equal(new Vec3(2f, 0f, 0f), AlongX.ClosestPoint(p));
        Assert.Equal(3f, AlongX.DistanceTo(p), Tolerance);
    }

    [Fact]
    public void ClosestPoint_PointBeforeStart_ReturnsStart()
    {
        Vec3 p = new(-1f, 0f, 1f);

        VectorAssert.Equal(new Vec3(0f, 0f, 0f), AlongX.ClosestPoint(p));
        Assert.Equal(1.41421f, AlongX.DistanceTo(p), Tolerance);
    }

    [Fact]
    public void ClosestPoint_PointAfterEnd_ReturnsEnd()
    {
        VectorAssert.Equal(new Vec3(5f, 0f, 0f), AlongX.ClosestPoint(new Vec3(7f, 0f, 0f)));
    }

    [Fact]
    public void ProjectionParameter_PointAboveMiddle_ReturnsHalf()
    {
        Assert.Equal(0.5f, AlongX.ProjectionParameter(new Vec3(2.5f, 0f, 9f)), Tolerance);
    }

    [Fact]
    public void ClosestPoint_DegenerateSegment_ReturnsItsPoint()
    {
        Vec3 p = new(4f, 0f, 5f);

        VectorAssert.Equal(new Vec3(1f, 0f, 1f), Degenerate.ClosestPoint(p));
        Assert.Equal(5f, Degenerate.DistanceTo(p), Tolerance);
    }
}
