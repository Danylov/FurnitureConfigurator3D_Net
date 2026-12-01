// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// A placed item together with the room it stands in, as returned by the API (a data transfer object).
// It gives the client only the fields it needs (the item as PlacedItemDto plus the layout id, name and room size,
// read through the navigation PlacedItem.Layout) and keeps the API format independent of the entity PlacedItem.
public sealed record PlacedItemLocationDto(
    // The item: product, position and angle.
    PlacedItemDto Item,

    // Id of the layout (room) the item stands in.
    int LayoutId,

    // Name of that layout, e.g. "Demo room".
    string LayoutName,

    // Room size along X, in meters.
    float RoomWidth,

    // Room size along Z, in meters.
    float RoomDepth);
