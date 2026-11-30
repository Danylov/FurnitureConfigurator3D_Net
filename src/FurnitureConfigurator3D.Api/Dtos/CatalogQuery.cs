namespace FurnitureConfigurator3D.Api.Dtos;

// Catalog filters as received by the API from the query string (a data transfer object).
// It takes from the client only the filters it may set (each one optional, combined with AND)
// and keeps the API format independent of the entity CatalogItem.
// ASP.NET Core creates it from the query string ([AsParameters] in CatalogEndpoints), so Rider does not see it being created.
// ReSharper disable once ClassNeverInstantiated.Global
public sealed record CatalogQuery(
    // Only items of this category (?categoryId=3).
    int? CategoryId,

    // Only items with Price >= MinPrice (?minPrice=100).
    decimal? MinPrice,

    // Only items with Price <= MaxPrice (?maxPrice=100).
    decimal? MaxPrice,

    // Only items whose name contains this text (?search=lamp); an empty string means no filter.
    string? Search);
