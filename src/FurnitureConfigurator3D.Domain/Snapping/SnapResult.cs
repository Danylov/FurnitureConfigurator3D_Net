// Result of WallSnapper.TrySnap. Scene uses Snapped for MoveOutcome; WallIndex and Gap are checked by the tests.

namespace FurnitureConfigurator3D.Domain.Snapping;

/// <summary>Result of an attempt to snap an object to a wall.</summary>
public sealed class SnapResult(bool snapped, int wallIndex, float gap)
{
    // Whether the object was pushed flush against a wall and turned with its back to it.
    public bool Snapped { get; } = snapped;

    // Index of the wall the object snapped to; -1 if it did not snap.
    public int WallIndex { get; } = wallIndex;

    // Gap to the wall before snapping (may be negative if the object went into the wall); 0 if it did not snap.
    public float Gap { get; } = gap;
}
