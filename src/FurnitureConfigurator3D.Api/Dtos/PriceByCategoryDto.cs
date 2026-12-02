// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// One row of the price report as returned by the API (a data transfer object): price statistics of one category.
// It gives the client only the fields it needs (the category name and the computed numbers, no list of items)
// and keeps the API format independent of the entities Category and CatalogItem.
public sealed record PriceByCategoryDto(
    // Category name, e.g. "Chairs".
    string CategoryName,

    // Number of catalog items in the category.
    int ItemCount,

    // Lowest price in the category.
    decimal MinPrice,

    // Highest price in the category.
    decimal MaxPrice,

    // Average price in the category, rounded to two digits after the point.
    decimal AvgPrice);
