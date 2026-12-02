using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Objects;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Objects;

public sealed class MovableObjectTests
{
    private static readonly Vec3 UnitSize = new(1f, 1f, 1f);

    // MoveTo places the object exactly at the given position.
    [Fact]
    public void MoveTo_SetsPosition()
    {
        Table table = new(1, Vec3.Zero, UnitSize);
        Vec3 target = new(2f, 0f, 3f);

        table.MoveTo(target);

        VectorAssert.Equal(target, table.Position);
    }

    // Rotate stores the given angle (radians) in RotationY.
    [Fact]
    public void Rotate_SetsRotationY()
    {
        Table table = new(1, Vec3.Zero, UnitSize);

        table.Rotate(0.7f);

        Assert.Equal(0.7f, table.RotationY, 1e-4f);
    }

    // A zero or negative size along any axis is rejected with ArgumentOutOfRangeException.
    [Theory]
    [InlineData(0f, 1f, 1f)]
    [InlineData(1f, -1f, 1f)]
    [InlineData(1f, 1f, 0f)]
    public void Ctor_NonPositiveSize_Throws(float x, float y, float z)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Table(1, Vec3.Zero, new Vec3(x, y, z)));
    }

    // The box of a 1 x 0.75 x 0.8 table at (2,0,3): centered on X and Z, from the floor up to its height.
    [Fact]
    public void GetAabb_TableAtPosition_ReturnsBoxAroundBase()
    {
        Table table = new(1, new Vec3(2f, 0f, 3f), new Vec3(1f, 0.75f, 0.8f));

        Aabb box = table.GetAabb();

        VectorAssert.Equal(new Vec3(1.5f, 0f, 2.6f), box.Min);
        VectorAssert.Equal(new Vec3(2.5f, 0.75f, 3.4f), box.Max);
    }

    // Each derived class gives its own TypeName, IsSolid and SnapsToWall through the base class reference.
    [Fact]
    public void Polymorphism_TypeNameIsSolidSnapsToWall()
    {
        List<MovableObject> objects =
        [
            new Chair(1, Vec3.Zero, UnitSize),
            new Table(2, Vec3.Zero, UnitSize),
            new Lamp(3, Vec3.Zero, UnitSize),
        ];

        List<(string TypeName, bool IsSolid, bool SnapsToWall)> actual =
            objects.Select(o => (o.TypeName, o.IsSolid, o.SnapsToWall)).ToList();

        Assert.Equal(
            [
                ("Chair", true, false),
                ("Table", true, true),
                ("Lamp", false, true),
            ],
            actual);
    }
}
