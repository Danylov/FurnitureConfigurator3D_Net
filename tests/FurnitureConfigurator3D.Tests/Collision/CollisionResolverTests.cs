using FurnitureConfigurator3D.Core.Collision;
using FurnitureConfigurator3D.Core.Geometry;
using FurnitureConfigurator3D.Core.Objects;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Collision;

public sealed class CollisionResolverTests
{
    private static readonly Vec3 UnitSize = new(1f, 1f, 1f);

    [Fact]
    public void Resolve_OverlapAlongX_PushesOutByMinimumPenetration()
    {
        Table a = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Table b = new(2, new Vec3(0.8f, 0f, 0.1f), UnitSize);

        bool result = CollisionResolver.Resolve(a, [b]);

        Assert.True(result);
        VectorAssert.Equal(new Vec3(-0.2f, 0f, 0f), a.Position);
    }

    [Fact]
    public void Resolve_NoOverlap_ReturnsFalseAndKeepsPosition()
    {
        Table a = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Table b = new(2, new Vec3(3f, 0f, 0f), UnitSize);

        bool result = CollisionResolver.Resolve(a, [b]);

        Assert.False(result);
        VectorAssert.Equal(new Vec3(0f, 0f, 0f), a.Position);
    }

    [Fact]
    public void Resolve_IdenticalPositions_PushesAlongXPositive()
    {
        Table a = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Table b = new(2, new Vec3(0f, 0f, 0f), UnitSize);

        CollisionResolver.Resolve(a, [b]);

        VectorAssert.Equal(new Vec3(1f, 0f, 0f), a.Position);
    }

    [Fact]
    public void Resolve_OtherIsLamp_Ignored()
    {
        Table a = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Lamp lamp = new(2, new Vec3(0.5f, 0f, 0f), UnitSize);

        bool result = CollisionResolver.Resolve(a, [lamp]);

        Assert.False(result);
        VectorAssert.Equal(new Vec3(0f, 0f, 0f), a.Position);
    }

    [Fact]
    public void Resolve_MovingIsLamp_ReturnsFalse()
    {
        Lamp lamp = new(1, new Vec3(0f, 0f, 0f), UnitSize);
        Table b = new(2, new Vec3(0.5f, 0f, 0f), UnitSize);

        bool result = CollisionResolver.Resolve(lamp, [b]);

        Assert.False(result);
        VectorAssert.Equal(new Vec3(0f, 0f, 0f), lamp.Position);
    }

    [Fact]
    public void Resolve_StackedObjects_NoCollision()
    {
        Table a = new(1, new Vec3(0f, 0.75f, 0f), new Vec3(1f, 0.5f, 1f));
        Table b = new(2, new Vec3(0f, 0f, 0f), new Vec3(1f, 0.75f, 1f));

        bool result = CollisionResolver.Resolve(a, [b]);

        Assert.False(result);
    }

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
