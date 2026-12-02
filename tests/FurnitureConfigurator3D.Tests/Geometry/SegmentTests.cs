using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Geometry;

public sealed class SegmentTests
{
    private const float Tolerance = 1e-4f;

    private static readonly Segment AlongX = new(new Vec3(0f, 0f, 0f), new Vec3(5f, 0f, 0f));

    private static readonly Segment Degenerate = new(new Vec3(1f, 0f, 1f), new Vec3(1f, 0f, 1f));

    // A wall from (0,0,0) to (5,0,0) runs along +X: its unit direction is (1,0,0).
    [Fact]
    public void Direction_SegmentAlongX_ReturnsUnitX()
    {
        VectorAssert.Equal(new Vec3(1f, 0f, 0f), AlongX.Direction);
    }

    // The normal of a wall along +X is the horizontal perpendicular (0,0,-1).
    [Fact]
    public void Normal_SegmentAlongX_ReturnsNegativeUnitZ()
    {
        VectorAssert.Equal(new Vec3(0f, 0f, -1f), AlongX.Normal);
    }

    // A point beside the middle of the wall: the closest point is its projection (2,0,0), at distance 3.
    [Fact]
    public void ClosestPoint_PointAboveMiddle_ReturnsProjectionOnSegment()
    {
        Vec3 p = new(2f, 0f, 3f);

        VectorAssert.Equal(new Vec3(2f, 0f, 0f), AlongX.ClosestPoint(p));
        Assert.Equal(3f, AlongX.DistanceTo(p), Tolerance);
    }

    // A point before the start of the wall: the closest point is the start (0,0,0), at distance √2.
    [Fact]
    public void ClosestPoint_PointBeforeStart_ReturnsStart()
    {
        Vec3 p = new(-1f, 0f, 1f);

        VectorAssert.Equal(new Vec3(0f, 0f, 0f), AlongX.ClosestPoint(p));
        Assert.Equal(1.41421f, AlongX.DistanceTo(p), Tolerance);
    }

    // A point past the end of the wall: the closest point is the end (5,0,0).
    [Fact]
    public void ClosestPoint_PointAfterEnd_ReturnsEnd()
    {
        VectorAssert.Equal(new Vec3(5f, 0f, 0f), AlongX.ClosestPoint(new Vec3(7f, 0f, 0f)));
    }

    // A point beside the middle of the wall projects to t = 0.5 (halfway from start to end).
    [Fact]
    public void ProjectionParameter_PointAboveMiddle_ReturnsHalf()
    {
        Assert.Equal(0.5f, AlongX.ProjectionParameter(new Vec3(2.5f, 0f, 9f)), Tolerance);
    }

    // A segment whose ends coincide: the closest point is that single point, at distance 5 from (4,0,5).
    [Fact]
    public void ClosestPoint_DegenerateSegment_ReturnsItsPoint()
    {
        Vec3 p = new(4f, 0f, 5f);

        VectorAssert.Equal(new Vec3(1f, 0f, 1f), Degenerate.ClosestPoint(p));
        Assert.Equal(5f, Degenerate.DistanceTo(p), Tolerance);
    }
}
