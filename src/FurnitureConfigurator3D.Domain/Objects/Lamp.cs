using FurnitureConfigurator3D.Domain.Geometry;

namespace FurnitureConfigurator3D.Domain.Objects;

/// <summary>Lamp: not solid (ignored by collisions), snaps to walls.</summary>
public sealed class Lamp(int id, Vec3 position, Vec3 size) : MovableObject(id, position, size)
{
    public override string TypeName => nameof(Lamp);

    public override bool IsSolid => false;
}
