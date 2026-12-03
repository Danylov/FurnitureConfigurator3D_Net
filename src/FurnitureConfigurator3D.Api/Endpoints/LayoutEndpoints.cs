using System.Diagnostics;
using FurnitureConfigurator3D.Api.Dtos;
using FurnitureConfigurator3D.Api.Filters;
using FurnitureConfigurator3D.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureConfigurator3D.Api.Endpoints;

// Defines (maps) the layout endpoints under /api/layouts (tag "Layouts" in Swagger): list, details, create and delete
// layouts; add, remove, read and move the items placed in them; reset the demo layout.
// Program.cs calls app.MapLayoutEndpoints() once at startup.
//
// Why TypedResults and Results<...>:
// - TypedResults.Ok(value), TypedResults.Created(url, value), TypedResults.NotFound(), TypedResults.NoContent()
//   return concrete types (Ok<T>, Created<T>, NotFound, NoContent) instead of the general IResult that
//   Results.Ok(...) returns. The type itself carries the status code and the type of the body, so ASP.NET Core
//   can describe the response in Swagger (OpenAPI) automatically, and the compiler checks what is returned.
// - A handler with one possible answer (GET list, POST) needs nothing more: the lambda's return type is inferred
//   from TypedResults.Ok(...) or TypedResults.Created(...).
// - A handler with several possible answers (200 or 404, 204 or 404) returns different types from different
//   branches, and C# cannot infer one type for them. So the return type is declared explicitly as a union:
//   Task<Results<Ok<LayoutDetailsDto>, NotFound>> means "asynchronously returns either 200 with LayoutDetailsDto
//   or 404". Each listed type converts to Results<...> implicitly, and Swagger shows every listed response.
public static class LayoutEndpoints
{
    // Extension method on the application: creates the /api/layouts route group and maps its handlers.
    // Each handler gets ILayoutService from DI and the request-abort CancellationToken from ASP.NET Core.
    public static void MapLayoutEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/layouts").WithTags("Layouts");

        // GET /api/layouts — all layouts with their item counts.
        group.MapGet("/", async (ILayoutService service, CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ListAsync(cancellationToken)));

        // GET /api/layouts/{id} — one layout with its placed items or 404.
        group.MapGet("/{id:int}", async Task<Results<Ok<LayoutDetailsDto>, NotFound>> (int id, ILayoutService service, CancellationToken cancellationToken) =>
        {
            var layout = await service.GetAsync(id, cancellationToken);
            return layout is null ? TypedResults.NotFound() : TypedResults.Ok(layout);
        });

        // POST /api/layouts — creates a layout: 201 with its address in the Location header, or 400 from ValidationFilter.
        // The request parameter is nullable so that a missing body reaches ValidationFilter (which answers 400)
        // instead of being rejected by ASP.NET Core earlier; after the filter it is never null.
        group.MapPost("/", async (CreateLayoutRequest? request, ILayoutService service, CancellationToken cancellationToken) =>
            {
                var layout = await service.CreateAsync(request!, cancellationToken);
                // 201 Created with the created layout in the body, so the client sees it at once from this one response.
                // The Location header only tells where the layout can be read later (GET /api/layouts/{id}, with its items);
                // no GET is made automatically (clients follow Location only for 3xx redirects, not for 201).
                return TypedResults.Created($"/api/layouts/{layout.Id}", layout);
            })
            // Attaches the filter to this endpoint only. After the arguments are bound, ASP.NET Core calls the filter
            // instead of the handler: on a missing or invalid body it answers 400 itself and the handler never runs;
            // otherwise it calls next(context), which runs the handler.
            .AddEndpointFilter<ValidationFilter<CreateLayoutRequest>>();

        // DELETE /api/layouts/{id} — deletes a layout with its items: 204 or 404.
        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (int id, ILayoutService service, CancellationToken cancellationToken) =>
            await service.DeleteAsync(id, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound());

        // POST /api/layouts/{id}/items — places a catalog item in the layout. ValidationFilter checks the body first
        // (ranges of X, Z and the angle); then the status from the service decides the answer:
        // 201 with the new item, 404 (no layout), 400 with the key CatalogItemId (no catalog item),
        // 400 with the key Target (outside the room) or 409 (the layout is full).
        group.MapPost("/{id:int}/items", async Task<Results<Created<PlacedItemDto>, NotFound, ValidationProblem, Conflict<ProblemDetails>>> (
                int id, AddPlacedItemRequest? request, ILayoutService service, CancellationToken cancellationToken) =>
            {
                var outcome = await service.AddItemAsync(id, request!, cancellationToken);
                return outcome.Status switch
                {
                    // Location points to GET /api/layouts/items/{itemId}, where the new item can be read later.
                    AddItemStatus.Ok => TypedResults.Created($"/api/layouts/items/{outcome.Item!.Id}", outcome.Item),
                    AddItemStatus.LayoutNotFound => TypedResults.NotFound(),
                    AddItemStatus.CatalogItemNotFound => TypedResults.ValidationProblem(new Dictionary<string, string[]>
                    {
                        ["CatalogItemId"] = ["Catalog item was not found."],
                    }),
                    AddItemStatus.OutsideRoom => TypedResults.ValidationProblem(new Dictionary<string, string[]>
                    {
                        ["Target"] = ["Target position is outside the room."],
                    }),
                    AddItemStatus.LimitReached => TypedResults.Conflict(new ProblemDetails
                    {
                        Status = StatusCodes.Status409Conflict,
                        Title = "Item limit reached",
                    }),
                    _ => throw new UnreachableException($"Unknown AddItemStatus {outcome.Status}."),
                };
            })
            // Same filter as for creating a layout, here for the body type AddPlacedItemRequest.
            .AddEndpointFilter<ValidationFilter<AddPlacedItemRequest>>();

        // DELETE /api/layouts/{id}/items/{itemId} — removes an item from the layout: 204 or 404.
        group.MapDelete("/{id:int}/items/{itemId:int}", async Task<Results<NoContent, NotFound>> (int id, int itemId, ILayoutService service, CancellationToken cancellationToken) =>
            await service.RemoveItemAsync(id, itemId, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound());

        // GET /api/layouts/items/{itemId} — a placed item together with the room it stands in, or 404.
        // The literal segment "items" does not conflict with /{id:int}: the int constraint matches only numbers.
        group.MapGet("/items/{itemId:int}", async Task<Results<Ok<PlacedItemLocationDto>, NotFound>> (int itemId, ILayoutService service, CancellationToken cancellationToken) =>
        {
            var location = await service.GetItemAsync(itemId, cancellationToken);
            return location is null ? TypedResults.NotFound() : TypedResults.Ok(location);
        });

        // POST /api/layouts/demo/reset — brings the demo layout back to its initial state and returns it (200).
        // Used by the button "Reset demo layout" on the demo page, so a tester needs no console commands.
        // The literal segment "demo" does not conflict with /{id:int}.
        group.MapPost("/demo/reset", async (ILayoutService service, CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ResetDemoLayoutAsync(cancellationToken)));

        // POST /api/layouts/{id}/items/{itemId}/move — moves an item to the requested point and corrects its position if needed
        // (rules: see ILayoutService.MoveItemAsync). Answers:
        // 200 with the final position, 400 with the key Target (target outside the room) or 400 from ValidationFilter.
        // A missing layout or item gives 404 too, but not from here: the service throws EntityNotFoundException
        // and GlobalExceptionHandler writes the 404 ProblemDetails answer.
        group.MapPost("/{id:int}/items/{itemId:int}/move", async Task<Results<Ok<MoveResultDto>, ValidationProblem>> (
                int id, int itemId, MoveItemRequest? request, ILayoutService service, CancellationToken cancellationToken) =>
            {
                var outcome = await service.MoveItemAsync(id, itemId, request!, cancellationToken);
                return outcome.Status switch
                {
                    MoveStatus.Ok => TypedResults.Ok(outcome.Result!),
                    MoveStatus.OutsideRoom => TypedResults.ValidationProblem(new Dictionary<string, string[]>
                    {
                        ["Target"] = ["Target position is outside the room."],
                    }),
                    _ => throw new UnreachableException($"Unknown MoveStatus {outcome.Status}."),
                };
            })
            // Same filter as for the other request bodies, here for MoveItemRequest.
            .AddEndpointFilter<ValidationFilter<MoveItemRequest>>();
    }
}
