using FurnitureConfigurator3D.Api.Dtos;
using FurnitureConfigurator3D.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FurnitureConfigurator3D.Api.Endpoints;

// Defines (maps) the catalog endpoints under /api/catalog (tag "Catalog" in Swagger).
// All of them are read-only: GET requests that return data and never change it.
// Program.cs calls app.MapCatalogEndpoints() once at startup.
// Why the handlers return TypedResults and Results<Ok<T>, NotFound>: see the comment of LayoutEndpoints.
public static class CatalogEndpoints
{
    // Extension method on the application: creates the /api/catalog route group and maps its five GET handlers.
    // Each handler gets ICatalogService from DI and the request-abort CancellationToken from ASP.NET Core.
    public static void MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/catalog").WithTags("Catalog");

        // GET /api/catalog — catalog items matching the filters. The route is the group prefix + "/";
        // the optional filters come from the query string (e.g. ?categoryId=3&search=lamp), which is not part
        // of the route: [AsParameters] binds each property of CatalogQuery from the query parameter with its name.
        group.MapGet("/", async ([AsParameters] CatalogQuery query, ICatalogService service, CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ListAsync(query, cancellationToken)));

        // GET /api/catalog/categories — all categories.
        group.MapGet("/categories", async (ICatalogService service, CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ListCategoriesAsync(cancellationToken)));

        // GET /api/catalog/{id} — one catalog item or 404.
        group.MapGet("/{id:int}", async Task<Results<Ok<CatalogItemDto>, NotFound>> (int id, ICatalogService service, CancellationToken cancellationToken) =>
        {
            var item = await service.GetAsync(id, cancellationToken);
            return item is null ? TypedResults.NotFound() : TypedResults.Ok(item);
        });

        // GET /api/catalog/categories/{id} — a category with its items or 404.
        group.MapGet("/categories/{id:int}", async Task<Results<Ok<CategoryDetailsDto>, NotFound>> (int id, ICatalogService service, CancellationToken cancellationToken) =>
        {
            var category = await service.GetCategoryAsync(id, cancellationToken);
            return category is null ? TypedResults.NotFound() : TypedResults.Ok(category);
        });

        // GET /api/catalog/{id}/placements — where a catalog item is placed, with layout names, or 404.
        group.MapGet("/{id:int}/placements", async Task<Results<Ok<CatalogItemPlacementsDto>, NotFound>> (int id, ICatalogService service, CancellationToken cancellationToken) =>
        {
            var placements = await service.GetPlacementsAsync(id, cancellationToken);
            return placements is null ? TypedResults.NotFound() : TypedResults.Ok(placements);
        });
    }
}
