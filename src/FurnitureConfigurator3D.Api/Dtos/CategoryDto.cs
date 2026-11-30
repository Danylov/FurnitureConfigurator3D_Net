// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// A category as returned by the API in the list of categories (a data transfer object).
// It gives the client only the fields it needs (the id and the name, without the list of items)
// and keeps the API format independent of the entity Category.
public sealed record CategoryDto(
    // Category id.
    int Id,

    // Category name, e.g. "Chairs".
    string Name);
