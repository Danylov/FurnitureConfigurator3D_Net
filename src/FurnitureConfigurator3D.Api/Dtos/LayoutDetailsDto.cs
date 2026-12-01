// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// A layout with its placed items as returned by the API (a data transfer object).
// It gives the client only the fields it needs (the items as PlacedItemDto, with product names)
// and keeps the API format independent of the entity Layout.
public sealed record LayoutDetailsDto(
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

    // Items placed in the room, ordered by id.
    List<PlacedItemDto> Items);
