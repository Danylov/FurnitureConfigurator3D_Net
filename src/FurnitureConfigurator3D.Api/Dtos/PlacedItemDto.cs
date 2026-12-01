// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// An item placed in a layout as returned by the API (a data transfer object).
// It gives the client only the fields it needs (including the product name and kind instead of the whole
// CatalogItem object, and the angle in degrees) and keeps the API format independent of the entity PlacedItem.
public sealed record PlacedItemDto(
    // Placed item id.
    int Id,

    // Id of the catalog item (product) that is placed.
    int CatalogItemId,

    // Product name, e.g. "Dining table".
    string CatalogItemName,

    // Kind of furniture: chair, table or lamp.
    string Kind,

    // Position on the floor along X, in meters (center of the item's base).
    float X,

    // Position on the floor along Z, in meters (center of the item's base).
    float Z,

    // Rotation around the vertical Y axis, in degrees (stored in the database in radians).
    float RotationYDegrees);
