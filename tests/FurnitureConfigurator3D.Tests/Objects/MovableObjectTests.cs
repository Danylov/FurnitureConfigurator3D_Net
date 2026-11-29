using FurnitureConfigurator3D.Core.Geometry;
using FurnitureConfigurator3D.Core.Objects;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Objects;

public sealed class MovableObjectTests
{
    private static readonly Vec3 UnitSize = new(1f, 1f, 1f);

    [Fact]
    public void MoveTo_SetsPosition()
    {
        Table table = new(1, Vec3.Zero, UnitSize);
        Vec3 target = new(2f, 0f, 3f);

        table.MoveTo(target);

        VectorAssert.Equal(target, table.Position);
    }

    [Fact]
    public void Rotate_SetsRotationY()
    {
        Table table = new(1, Vec3.Zero, UnitSize);

        table.Rotate(0.7f);

        Assert.Equal(0.7f, table.RotationY, 1e-4f);
    }

    [Theory]
    [InlineData(0f, 1f, 1f)]
    [InlineData(1f, -1f, 1f)]
    [InlineData(1f, 1f, 0f)]
    public void Ctor_NonPositiveSize_Throws(float x, float y, float z)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Table(1, Vec3.Zero, new Vec3(x, y, z)));
    }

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
