// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// The result of moving an item as returned by the API (a data transfer object).
// It gives the client only the fields it needs (where the item ended up and what happened on the way, with the angle
// in degrees) and keeps the API format independent of the class MoveOutcome (the result of Scene.MoveObject).
public sealed record MoveResultDto(
    // Id of the moved item.
    int ItemId,

    // Final position on the floor along X, in meters (after snapping, collisions and keeping inside the room).
    float X,

    // Final position on the floor along Z, in meters.
    float Z,

    // Final rotation around the vertical Y axis, in degrees (changes only when the item snapped to a wall).
    float RotationYDegrees,

    // Whether the item snapped to a wall.
    bool Snapped,

    // Whether the item was pushed out of another solid item.
    bool PushedByCollision);
