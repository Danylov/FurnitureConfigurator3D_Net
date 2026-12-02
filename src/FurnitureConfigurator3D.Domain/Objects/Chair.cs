using FurnitureConfigurator3D.Domain.Geometry;

namespace FurnitureConfigurator3D.Domain.Objects;

/// <summary>Chair: solid, does not snap to walls.</summary>
public sealed class Chair(int id, Vec3 position, Vec3 size) : MovableObject(id, position, size)
{
    public override string TypeName => nameof(Chair);

    public override bool SnapsToWall => false;
}
