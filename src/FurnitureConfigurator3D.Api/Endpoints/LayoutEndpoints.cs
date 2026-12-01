using FurnitureConfigurator3D.Api.Dtos;
using FurnitureConfigurator3D.Api.Filters;
using FurnitureConfigurator3D.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FurnitureConfigurator3D.Api.Endpoints;

// Defines (maps) the layout endpoints under /api/layouts (tag "Layouts" in Swagger): list, details, create, delete.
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
    }
}
