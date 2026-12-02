using FurnitureConfigurator3D.Domain.Collision;
using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Objects;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Collision;

public sealed class CollisionResolverTests
{
    private static readonly Vec3 UnitSize = new(1f, 1f, 1f);

    // Two tables overlap by 0.2 along X and by 0.9 along Z: the moved table is pushed back along X (the smaller overlap) by exactly 0.2.
    [Fact]
    public void Resolve_OverlapAlongX_PushesOutByMinimumPenetration()
    {
        Table a = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Table b = new(2, new Vec3(0.8f, 0f, 0.1f), UnitSize);

        bool result = CollisionResolver.Resolve(a, [b]);

        Assert.True(result);
        VectorAssert.Equal(new Vec3(-0.2f, 0f, 0f), a.Position);
    }

    // Tables 3 m apart do not overlap: Resolve reports no shift and the position stays the same.
    [Fact]
    public void Resolve_NoOverlap_ReturnsFalseAndKeepsPosition()
    {
        Table a = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Table b = new(2, new Vec3(3f, 0f, 0f), UnitSize);

        bool result = CollisionResolver.Resolve(a, [b]);

        Assert.False(result);
        VectorAssert.Equal(new Vec3(0f, 0f, 0f), a.Position);
    }

    // Two tables at the same point: equal overlaps on X and Z, so the push goes along X in the positive direction.
    [Fact]
    public void Resolve_IdenticalPositions_PushesAlongXPositive()
    {
        Table a = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Table b = new(2, new Vec3(0f, 0f, 0f), UnitSize);

        CollisionResolver.Resolve(a, [b]);

        VectorAssert.Equal(new Vec3(1f, 0f, 0f), a.Position);
    }

    // A lamp is not solid: a table overlapping it is not pushed.
    [Fact]
    public void Resolve_OtherIsLamp_Ignored()
    {
        Table a = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Lamp lamp = new(2, new Vec3(0.5f, 0f, 0f), UnitSize);

        bool result = CollisionResolver.Resolve(a, [lamp]);

        Assert.False(result);
        VectorAssert.Equal(new Vec3(0f, 0f, 0f), a.Position);
    }

    // A moved lamp is not solid: Resolve returns false at once and does not move it.
    [Fact]
    public void Resolve_MovingIsLamp_ReturnsFalse()
    {
        Lamp lamp = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Table b = new(2, new Vec3(0.5f, 0f, 0f), UnitSize);

        bool result = CollisionResolver.Resolve(lamp, [b]);

        Assert.False(result);
        VectorAssert.Equal(new Vec3(0f, 0f, 0f), lamp.Position);
    }

    // One object stands exactly on top of another: touching along Y is not an intersection, so nothing is pushed.
    [Fact]
    public void Resolve_StackedObjects_NoCollision()
    {
        Table a = new(1, new Vec3(0f, 0.75f, 0f), new Vec3(1f, 0.5f, 1f));
        Table b = new(2, new Vec3(0f, 0f, 0f), new Vec3(1f, 0.75f, 1f));

        bool result = CollisionResolver.Resolve(a, [b]);

        Assert.False(result);
    }

    // A table squeezed between two neighbors is pushed back and forth: Resolve stops after four passes instead of looping forever.
    [Fact]
    public void Resolve_SqueezedBetweenTwo_TerminatesAfterFourPasses()
    {
        Table a = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Table b = new(2, new Vec3(0.9f, 0f, 0f), UnitSize);
        Table c = new(3, new Vec3(-0.9f, 0f, 0f), UnitSize);

        bool result = CollisionResolver.Resolve(a, [b, c]);

        Assert.True(result);
    }
}
