using FurnitureConfigurator3D.Domain.Collision;
using FurnitureConfigurator3D.Domain.Exceptions;
using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Objects;
using FurnitureConfigurator3D.Domain.Snapping;

namespace FurnitureConfigurator3D.Domain.Scenes;

// Layout (the Api database entity) is the saved state of a room, and Scene is a temporary model in which this state
// is recalculated by the placement rules (walls, other items, room bounds) and saved back to the Layout. A Scene lives for one request: it calculates
// where an item ends up, and the result is written back to the Layout.
//
// Scene is the room together with everything in it and the rules for moving things around
// (the word comes from 3D graphics, where a "scene" is all the content of a 3D world processed together):
//   - the room itself: size _roomWidth × _roomDepth and its four walls (_walls);
//   - the objects in it (_objects): chairs, tables, lamps with their positions and rotations;
//   - the moving rules: snapping to a wall (_snapper), pushing apart on collision (CollisionResolver)
//     and keeping objects inside the room (KeepInsideRoom).
//
// Scene vs Layout (the Api database entity):
//   - Layout is the saved arrangement (room size and placed items); it lives in MySQL permanently
//     and only stores data.
//   - Scene is the working in-memory model of the same room; it lives for a single request
//     and moves items by the placement rules (snapping to walls, pushing out of other items, keeping inside the room).
// To move an item, LayoutService reads the Layout from the database, builds a Scene from it
// (room size and all items), calls MoveObject and writes the final position back to the database.
// After that the Scene is no longer needed.

/// <summary>A rectangular room with walls and objects that can be moved inside it.</summary>
public sealed class Scene
{
    // Objects of the room by their id (key: obj.Id); ids are unique within the scene.
    private readonly Dictionary<int, MovableObject> _objects;

    // The four walls of the room, in order: along X at Z = 0, along Z at X = width,
    // back along X at Z = depth, back along Z at X = 0. WallSnapper reports a wall by its index in this list.
    private readonly List<Segment> _walls;

    // Snaps a moved object to the nearest wall; holds the snap threshold.
    private readonly WallSnapper _snapper;

    // Room size along X, in meters (the room spans 0..width).
    private readonly float _roomWidth;

    // Room size along Z, in meters (the room spans 0..depth).
    private readonly float _roomDepth;

    // Creates an empty room of the given size with its four walls.
    // snapThreshold: how close to a wall (in meters) an object must be to snap to it; 0.3 by default.
    // Throws ArgumentOutOfRangeException if the width, the depth or the threshold is not positive.
    public Scene(float roomWidth, float roomDepth, float snapThreshold = 0.3f)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(roomWidth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(roomDepth);

        _roomWidth = roomWidth;
        _roomDepth = roomDepth;
        _objects = new Dictionary<int, MovableObject>();
        _snapper = new WallSnapper(snapThreshold);

        // Four walls around the room: (0,0,0) → (w,0,0) → (w,0,d) → (0,0,d) → (0,0,0).
        Vec3 corner0 = new(0f, 0f, 0f);
        Vec3 corner1 = new(roomWidth, 0f, 0f);
        Vec3 corner2 = new(roomWidth, 0f, roomDepth);
        Vec3 corner3 = new(0f, 0f, roomDepth);
        _walls =
        [
            new Segment(corner0, corner1),
            new Segment(corner1, corner2),
            new Segment(corner2, corner3),
            new Segment(corner3, corner0),
        ];
    }

    // Puts an object into the room as it is (no snapping or collision checks).
    // Throws ArgumentNullException for null and DuplicateEntityException if an object with the same id is already there.
    public void AddObject(MovableObject obj)
    {
        ArgumentNullException.ThrowIfNull(obj);

        if (!_objects.TryAdd(obj.Id, obj))
        {
            throw new DuplicateEntityException("MovableObject", obj.Id);
        }
    }

    // Moves the object with the given id to target (its Y is ignored) and applies the room rules:
    // snapping to a wall, pushing out of solid neighbors and keeping the object inside the room.
    // Returns where the object ended up and what happened; throws EntityNotFoundException for an unknown id.
    public MoveOutcome MoveObject(int id, Vec3 target)
    {
        if (!_objects.TryGetValue(id, out MovableObject? obj))
        {
            throw new EntityNotFoundException("MovableObject", id);
        }

        // The target height is ignored: objects always stay at their own Y.
        obj.MoveTo(new Vec3(target.X, obj.Position.Y, target.Z));

        // The order matters: snap to a wall first, then resolve collisions, then keep the object inside the room.
        SnapResult snap = _snapper.TrySnap(obj, _walls);
        bool pushed = CollisionResolver.Resolve(obj, _objects.Values);
        KeepInsideRoom(obj);

        return new MoveOutcome(obj.Position, obj.RotationY, snap.Snapped, pushed);
    }

    // Brings back an object whose box sticks out of the room: a chair (it does not snap to walls)
    // or an object pushed through a wall by a collision. Shifts it along X and/or Z exactly by how far it sticks out.
    private void KeepInsideRoom(MovableObject obj)
    {
        Aabb aabb = obj.GetAabb();

        float dx = 0f;
        if (aabb.Min.X < 0f)
        {
            dx = -aabb.Min.X;
        }
        else if (aabb.Max.X > _roomWidth)
        {
            dx = _roomWidth - aabb.Max.X;
        }

        float dz = 0f;
        if (aabb.Min.Z < 0f)
        {
            dz = -aabb.Min.Z;
        }
        else if (aabb.Max.Z > _roomDepth)
        {
            dz = _roomDepth - aabb.Max.Z;
        }

        if (dx != 0f || dz != 0f)
        {
            Vec3 position = obj.Position;
            obj.MoveTo(new Vec3(position.X + dx, position.Y, position.Z + dz));
        }
    }
}
