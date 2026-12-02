using FurnitureConfigurator3D.Domain.Exceptions;
using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Objects;
using FurnitureConfigurator3D.Domain.Scenes;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Scenes;

public sealed class SceneTests
{
    private static readonly Vec3 TableSize = new(1.2f, 0.75f, 0.8f);

    private static readonly Vec3 ChairSize = new(0.45f, 0.9f, 0.45f);

    private static readonly Vec3 UnitSize = new(1f, 1f, 1f);

    private readonly Scene _scene = new(6f, 5f);

    // A room with zero width or negative depth is rejected with ArgumentOutOfRangeException.
    [Fact]
    public void Ctor_NonPositiveRoomSize_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Scene(0f, 5f));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Scene(6f, -1f));
    }

    // Two objects with the same id cannot be added to one scene.
    [Fact]
    public void AddObject_DuplicateId_ThrowsDuplicateEntityException()
    {
        _scene.AddObject(new Table(1, new Vec3(3f, 0f, 2.5f), TableSize));

        Assert.Throws<DuplicateEntityException>(() => _scene.AddObject(new Table(1, new Vec3(1f, 0f, 1f), TableSize)));
    }

    // Moving an object that is not in the scene fails with EntityNotFoundException.
    [Fact]
    public void MoveObject_UnknownId_ThrowsEntityNotFound()
    {
        Assert.Throws<EntityNotFoundException>(() => _scene.MoveObject(99, new Vec3(3f, 0f, 3f)));
    }

    // A table moved into free space far from walls and objects ends up exactly at the target.
    [Fact]
    public void MoveObject_FreeSpace_MovesToTarget()
    {
        _scene.AddObject(new Table(1, new Vec3(3f, 0f, 2.5f), TableSize));

        MoveOutcome outcome = _scene.MoveObject(1, new Vec3(3f, 0f, 3f));

        VectorAssert.Equal(new Vec3(3f, 0f, 3f), outcome.FinalPosition);
        Assert.False(outcome.Snapped);
        Assert.False(outcome.PushedByCollision);
    }

    // A table moved 0.1 m from the back wall (Z = 5) snaps to it and turns to face into the room (-Z).
    [Fact]
    public void MoveObject_NearWall_SnapsAndRotates()
    {
        _scene.AddObject(new Table(1, new Vec3(3f, 0f, 2.5f), TableSize));

        MoveOutcome outcome = _scene.MoveObject(1, new Vec3(3f, 0f, 4.5f));

        VectorAssert.Equal(new Vec3(3f, 0f, 4.6f), outcome.FinalPosition);
        Assert.True(outcome.Snapped);
        VectorAssert.Equal(new Vec3(0f, 0f, -1f), Matrix3.RotationY(outcome.FinalRotationY) * Vec3.UnitZ);
    }

    // A chair near the wall does not snap: it stays exactly where it was put.
    [Fact]
    public void MoveObject_Chair_NearWall_NotSnapped()
    {
        _scene.AddObject(new Chair(1, new Vec3(3f, 0f, 2.5f), ChairSize));

        MoveOutcome outcome = _scene.MoveObject(1, new Vec3(3f, 0f, 4.5f));

        VectorAssert.Equal(new Vec3(3f, 0f, 4.5f), outcome.FinalPosition);
        Assert.False(outcome.Snapped);
    }

    // Table A moved into table B overlaps it by 0.4 along X and is pushed back to X = 2.0.
    [Fact]
    public void MoveObject_IntoNeighbor_PushedOut()
    {
        _scene.AddObject(new Table(1, new Vec3(1.5f, 0f, 1.5f), UnitSize));
        _scene.AddObject(new Table(2, new Vec3(3f, 0f, 1.5f), UnitSize));

        MoveOutcome outcome = _scene.MoveObject(1, new Vec3(2.4f, 0f, 1.5f));

        VectorAssert.Equal(new Vec3(2f, 0f, 1.5f), outcome.FinalPosition);
        Assert.True(outcome.PushedByCollision);
    }

    // The target height Y = 5 is ignored: the table stays on the floor.
    [Fact]
    public void MoveObject_IgnoresTargetY()
    {
        _scene.AddObject(new Table(1, new Vec3(3f, 0f, 2.5f), TableSize));

        MoveOutcome outcome = _scene.MoveObject(1, new Vec3(3f, 5f, 3f));

        Assert.Equal(0f, outcome.FinalPosition.Y, 1e-4f);
    }

    // A chair placed with its center 0.1 m from the wall sticks out by 0.125 m and is brought back inside the room.
    [Fact]
    public void MoveObject_ChairPartlyOutside_KeptInsideRoom()
    {
        _scene.AddObject(new Chair(1, new Vec3(3f, 0f, 2.5f), ChairSize));

        MoveOutcome outcome = _scene.MoveObject(1, new Vec3(0.1f, 0f, 2.5f));

        VectorAssert.Equal(new Vec3(0.225f, 0f, 2.5f), outcome.FinalPosition);
        Assert.False(outcome.Snapped);
    }

    // A chair is pushed by a table through the wall (to X = 0.1, 0.1 m outside) and then brought back inside to X = 0.2.
    [Fact]
    public void MoveObject_PushedThroughWall_KeptInsideRoom()
    {
        _scene.AddObject(new Chair(1, new Vec3(3f, 0f, 2.5f), new Vec3(0.4f, 0.9f, 0.6f)));
        _scene.AddObject(new Table(2, new Vec3(0.8f, 0f, 2.5f), UnitSize));

        MoveOutcome outcome = _scene.MoveObject(1, new Vec3(0.5f, 0f, 2.5f));

        VectorAssert.Equal(new Vec3(0.2f, 0f, 2.5f), outcome.FinalPosition);
        Assert.True(outcome.PushedByCollision);
    }
}
