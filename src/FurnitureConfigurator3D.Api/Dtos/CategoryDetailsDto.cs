// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// A category with its catalog items as returned by the API (a data transfer object).
// It gives the client only the fields it needs (the items as CatalogItemDto, read through Category.Items)
// and keeps the API format independent of the entity Category.
public sealed record CategoryDetailsDto(
    // Category id.
    int Id,

    // Category name, e.g. "Lamps".
    string Name,

    // Catalog items of the category, ordered by id.
    List<CatalogItemDto> Items);
