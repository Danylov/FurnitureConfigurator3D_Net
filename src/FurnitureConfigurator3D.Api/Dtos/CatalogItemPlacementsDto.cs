// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// Where a catalog item is placed, as returned by the API (a data transfer object).
// It gives the client only the fields it needs (the item id and name plus its placements, read through
// CatalogItem.PlacedItems and PlacedItem.Layout) and keeps the API format independent of the entity CatalogItem.
public sealed record CatalogItemPlacementsDto(
    // Catalog item id.
    int CatalogItemId,

    // Product name, e.g. "Oak chair".
    string CatalogItemName,

    // All placements of the item in all layouts, ordered by placed item id; empty if it is not placed anywhere.
    List<PlacementDto> Placements);
