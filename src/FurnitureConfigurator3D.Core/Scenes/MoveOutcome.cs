using FurnitureConfigurator3D.Core.Geometry;

namespace FurnitureConfigurator3D.Core.Scenes;

/// <summary>Result of moving an object in a scene: where it ended up and what happened on the way.</summary>
public sealed class MoveOutcome(Vec3 finalPosition, float finalRotationY, bool snapped, bool pushedByCollision)
{
    public Vec3 FinalPosition { get; } = finalPosition;

    public float FinalRotationY { get; } = finalRotationY;

    public bool Snapped { get; } = snapped;

    public bool PushedByCollision { get; } = pushedByCollision;
}
