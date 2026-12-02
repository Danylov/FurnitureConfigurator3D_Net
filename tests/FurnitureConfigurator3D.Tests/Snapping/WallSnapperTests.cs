using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Objects;
using FurnitureConfigurator3D.Domain.Snapping;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Snapping;

public sealed class WallSnapperTests
{
    private static readonly Vec3 TableSize = new(1f, 0.75f, 0.6f);

    private static readonly Segment W0 = new(new Vec3(0f, 0f, 0f), new Vec3(5f, 0f, 0f));

    private static readonly Segment W1 = new(new Vec3(5f, 0f, 0f), new Vec3(5f, 0f, 4f));

    private readonly WallSnapper _snapper = new(0.3f);

    // A table 0.2 m from the wall (below the 0.3 threshold) is pushed flush to it and turned to face into the room.
    [Fact]
    public void TrySnap_TableNearWall_SnapsAndFacesIntoRoom()
    {
        Table table = new(1, new Vec3(2f, 0f, 0.5f), TableSize);

        SnapResult result = _snapper.TrySnap(table, [W0]);

        Assert.True(result.Snapped);
        Assert.Equal(0.2f, result.Gap, 1e-4f);
        Assert.Equal(0, result.WallIndex);
        VectorAssert.Equal(new Vec3(2f, 0f, 0.3f), table.Position);
        VectorAssert.Equal(new Vec3(0f, 0f, 1f), Forward(table));
    }

    // The same table on the other side of the wall snaps from that side and faces the opposite way.
    [Fact]
    public void TrySnap_TableOnOtherSideOfWall_SnapsFromThatSide()
    {
        Table table = new(1, new Vec3(2f, 0f, -0.5f), TableSize);

        SnapResult result = _snapper.TrySnap(table, [W0]);

        Assert.True(result.Snapped);
        VectorAssert.Equal(new Vec3(2f, 0f, -0.3f), table.Position);
        VectorAssert.Equal(new Vec3(0f, 0f, -1f), Forward(table));
    }

    // A table that goes 0.2 m into the wall (negative gap) is pushed back out to stand flush with it.
    [Fact]
    public void TrySnap_TableGoesIntoWall_PushedOutToWall()
    {
        Table table = new(1, new Vec3(2f, 0f, 0.1f), TableSize);

        SnapResult result = _snapper.TrySnap(table, [W0]);

        Assert.True(result.Snapped);
        VectorAssert.Equal(new Vec3(2f, 0f, 0.3f), table.Position);
    }

    // A table 1.7 m from the wall (above the threshold) is left where it is.
    [Fact]
    public void TrySnap_TableFarFromWall_NotSnapped()
    {
        Table table = new(1, new Vec3(2f, 0f, 2f), TableSize);

        SnapResult result = _snapper.TrySnap(table, [W0]);

        Assert.False(result.Snapped);
        Assert.Equal(-1, result.WallIndex);
        VectorAssert.Equal(new Vec3(2f, 0f, 2f), table.Position);
    }

    // A table beyond the end of the wall is not in front of it, so it does not snap.
    [Fact]
    public void TrySnap_ProjectionOutsideSegment_NotSnapped()
    {
        Table table = new(1, new Vec3(7f, 0f, 0.5f), TableSize);

        SnapResult result = _snapper.TrySnap(table, [W0]);

        Assert.False(result.Snapped);
        VectorAssert.Equal(new Vec3(7f, 0f, 0.5f), table.Position);
    }

    // A chair never snaps to walls (SnapsToWall = false), even right next to one.
    [Fact]
    public void TrySnap_Chair_NotSnapped()
    {
        Chair chair = new(1, new Vec3(2f, 0f, 0.5f), TableSize);

        SnapResult result = _snapper.TrySnap(chair, [W0]);

        Assert.False(result.Snapped);
        VectorAssert.Equal(new Vec3(2f, 0f, 0.5f), chair.Position);
    }

    // Snapping to a wall along Z: the table is pushed to X = 4.5 and turned to face -X, into the room.
    [Fact]
    public void TrySnap_TableNearWallAlongZ_SnapsAndFacesNegativeX()
    {
        Table table = new(1, new Vec3(4.3f, 0f, 2f), TableSize);

        SnapResult result = _snapper.TrySnap(table, [W1]);

        Assert.True(result.Snapped);
        VectorAssert.Equal(new Vec3(4.5f, 0f, 2f), table.Position);
        VectorAssert.Equal(new Vec3(-1f, 0f, 0f), Forward(table));
    }

    // A table in a corner is near two walls: it snaps to the one with the smaller gap (-0.3 < 0.15), wall 1.
    [Fact]
    public void TrySnap_TwoWalls_ChoosesSmallestGap()
    {
        Table table = new(1, new Vec3(4.8f, 0f, 0.45f), TableSize);

        SnapResult result = _snapper.TrySnap(table, [W0, W1]);

        Assert.True(result.Snapped);
        Assert.Equal(1, result.WallIndex);
        VectorAssert.Equal(new Vec3(4.5f, 0f, 0.45f), table.Position);
    }

    // A snap threshold of zero is rejected with ArgumentOutOfRangeException.
    [Fact]
    public void Ctor_ZeroThreshold_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new WallSnapper(0f));
    }

    // The object's "front" direction: the Z axis turned by the object's RotationY.
    private static Vec3 Forward(MovableObject obj)
    {
        return Matrix3.RotationY(obj.RotationY) * Vec3.UnitZ;
    }
}
