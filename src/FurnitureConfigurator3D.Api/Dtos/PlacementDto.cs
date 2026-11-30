// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// One placement of a catalog item as returned by the API (a data transfer object).
// It gives the client only the fields it needs (including the layout name instead of the whole Layout object)
// and keeps the API format independent of the entity PlacedItem.
public sealed record PlacementDto(
    // Id of the placed item (PlacedItem).
    int PlacedItemId,

    // Id of the layout (room) the item stands in.
    int LayoutId,

    // Name of that layout, e.g. "Demo room"; read through the navigation PlacedItem.Layout.
    string LayoutName,

    // Position on the floor along X, in meters.
    float X,

    // Position on the floor along Z, in meters.
    float Z);
