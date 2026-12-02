using FurnitureConfigurator3D.Api.Services;

namespace FurnitureConfigurator3D.Api.Endpoints;

// Defines (maps) the report endpoints under /api/reports (tag "Reports" in Swagger). All of them only read data.
// Program.cs calls app.MapReportEndpoints() once at startup.
public static class ReportEndpoints
{
    // Extension method on the application: creates the /api/reports route group and maps its handlers.
    // Each handler gets IReportService from DI and the request-abort CancellationToken from ASP.NET Core.
    public static void MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports").WithTags("Reports");

        // GET /api/reports/price-by-category — price statistics of every category.
        group.MapGet("/price-by-category", async (IReportService service, CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.PriceByCategoryAsync(cancellationToken)));

        // GET /api/reports/layout-cost — the number of items and their total price for every layout (read from a SQL view).
        group.MapGet("/layout-cost", async (IReportService service, CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.LayoutCostAsync(cancellationToken)));
    }
}
