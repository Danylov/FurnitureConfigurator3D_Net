using FurnitureConfigurator3D.Domain.Geometry;

namespace FurnitureConfigurator3D.Domain.Objects;

/// <summary>Table: solid, snaps to walls.</summary>
public sealed class Table(int id, Vec3 position, Vec3 size) : MovableObject(id, position, size)
{
    public override string TypeName => nameof(Table);
}
