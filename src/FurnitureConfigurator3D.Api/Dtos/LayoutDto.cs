// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// A layout in the list of layouts as returned by the API (a data transfer object).
// It gives the client only the fields it needs (including the item count instead of the whole item list)
// and keeps the API format independent of the entity Layout.
public sealed record LayoutDto(
    // Layout id.
    int Id,

    // Layout name, e.g. "Demo room".
    string Name,

    // When the layout was created (UTC).
    DateTime CreatedAt,

    // Room size along X, in meters.
    float RoomWidth,

    // Room size along Z, in meters.
    float RoomDepth,

    // Number of items placed in the room.
    int ItemCount);
