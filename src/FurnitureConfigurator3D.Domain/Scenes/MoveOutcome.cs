// Result of Scene.MoveObject. LayoutService (commit 15) writes FinalPosition and FinalRotationY back to the
// PlacedItem in the database and returns all four values to the client as MoveResultDto.

using FurnitureConfigurator3D.Domain.Geometry;

namespace FurnitureConfigurator3D.Domain.Scenes;

/// <summary>Result of moving an object in a scene: where it ended up and what happened on the way.</summary>
public sealed class MoveOutcome(Vec3 finalPosition, float finalRotationY, bool snapped, bool pushedByCollision)
{
    // Where the object ended up after snapping, collisions and keeping inside the room.
    public Vec3 FinalPosition { get; } = finalPosition;

    // Final rotation around Y, in radians (changes only when the object snapped to a wall).
    public float FinalRotationY { get; } = finalRotationY;

    // Whether the object snapped to a wall.
    public bool Snapped { get; } = snapped;

    // Whether the object was pushed out of another solid object.
    public bool PushedByCollision { get; } = pushedByCollision;
}
