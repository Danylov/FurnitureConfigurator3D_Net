// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// A catalog item as returned by the API (a data transfer object).
// It gives the client only the fields it needs (including the category name instead of the whole Category object)
// and keeps the API format independent of the entity CatalogItem.
public sealed record CatalogItemDto(
    // Catalog item id.
    int Id,

    // Product name, e.g. "Oak chair".
    string Name,

    // Id of the category.
    int CategoryId,

    // Name of the category, e.g. "Chairs".
    string CategoryName,

    // Price with two digits after the point.
    decimal Price,

    // Size along X, in meters.
    float Width,

    // Size along Z, in meters.
    float Depth,

    // Size along Y (height), in meters.
    float Height,

    // Kind of furniture: chair, table or lamp.
    string Kind);
