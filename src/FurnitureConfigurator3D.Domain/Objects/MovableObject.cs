using FurnitureConfigurator3D.Domain.Geometry;

namespace FurnitureConfigurator3D.Domain.Objects;

/// <summary>Base class for a furniture object that can be moved and rotated in the room.</summary>
public abstract class MovableObject
{
    protected MovableObject(int id, Vec3 position, Vec3 size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size.X);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size.Y);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size.Z);

        Id = id;
        Position = position;
        Size = size;
    }

    // Identifier; in the Api it is the PlacedItem id, so Scene finds the object by it.
    public int Id { get; }

    // Center of the object's base (Y is its bottom face), in meters; changed only by MoveTo.
    public Vec3 Position { get; private set; }

    // Full size along X, Y and Z.
    public Vec3 Size { get; }

    // Rotation around the vertical Y axis, in radians; changed only by Rotate.
    public float RotationY { get; private set; }

    // Name of the concrete type: "Chair", "Table" or "Lamp".
    public abstract string TypeName { get; }

    // Whether the object takes part in collision checks (CollisionResolver.Resolve).
    // Solid objects (chair, table) occupy space: if a moved solid object overlaps another solid object,
    // it is pushed out along the axis with the smaller overlap, exactly by the overlap.
    // A non-solid object (lamp) creates no collisions: when it is moved it is not pushed out,
    // and when another object is moved it neither stops nor pushes that object.
    // This lets a thin floor lamp stand right next to a chair or over the edge of a table.
    // Only Lamp overrides it to false.
    public virtual bool IsSolid => true;

    // Whether the object snaps to a wall (WallSnapper.TrySnap). The object always stays on the floor:
    // it is moved in the XZ plane and its height Y never changes. If after a move the object is closer
    // to a wall than the snap threshold (0.3 m) or even goes into the wall, it is pushed flush against
    // the wall and turned with its back to it, facing into the room.
    // Snapping objects: table, floor lamp. A chair (false) stays where it was put, even next to a wall.
    // Only Chair overrides it to false.
    public virtual bool SnapsToWall => true;

    public void MoveTo(Vec3 newPosition)
    {
        Position = newPosition;
    }

    public void Rotate(float rotationYRadians)
    {
        RotationY = rotationYRadians;
    }

    // Box around the object: Position is the center of its base. Rotation is not taken into account.
    public Aabb GetAabb()
    {
        return new Aabb(
            new Vec3(Position.X - (Size.X / 2f), Position.Y, Position.Z - (Size.Z / 2f)),
            new Vec3(Position.X + (Size.X / 2f), Position.Y + Size.Y, Position.Z + (Size.Z / 2f)));
    }
}
