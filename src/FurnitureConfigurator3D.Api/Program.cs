using FurnitureConfigurator3D.Api.Data;
using FurnitureConfigurator3D.Api.Endpoints;
using FurnitureConfigurator3D.Api.Errors;
using FurnitureConfigurator3D.Api.Mapping;
using FurnitureConfigurator3D.Api.Options;
using FurnitureConfigurator3D.Api.Services;
using Microsoft.EntityFrameworkCore;

// Creates the application builder: reads configuration (appsettings.json, appsettings.{Environment}.json,
// environment variables, command-line args), sets up logging and the Kestrel web server.
var builder = WebApplication.CreateBuilder(args);

// Registers BUILT-IN (predefined) services of the framework and libraries in the DI container.
// Each AddXxx() call registers a whole set of ready-made services; their lifetimes are chosen inside the method.
// AddEndpointsApiExplorer collects metadata about Minimal API endpoints (routes, parameters, tags);
// AddSwaggerGen builds the OpenAPI (Swagger) document from that metadata.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core. The database is chosen by the Database:Provider flag, like the other startup flags:
//   - "MySql" (appsettings.json): the real database. The server version is given explicitly, so dotnet ef
//     does not connect to the database to detect it (migrations can be created without a running server).
//   - "InMemory" (appsettings.Testing.json): an in-memory database for tests; no Docker or MySQL is needed.
var databaseProvider = builder.Configuration.GetValue<string>("Database:Provider");
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(o =>
{
    switch (databaseProvider)
    {
        case "MySql":
            o.UseMySql(connectionString, ServerVersion.Parse("8.0.36-mysql"));
            break;
        case "InMemory":
            o.UseInMemoryDatabase("furnitureconfigurator3d");
            break;
        default:
            throw new InvalidOperationException(
                $"Unknown Database:Provider '{databaseProvider}'. Expected 'MySql' or 'InMemory'.");
    }

    // Lazy loading (package Microsoft.EntityFrameworkCore.Proxies): EF Core creates proxy subclasses of the entities
    // that load a virtual navigation on its first access. Turned on for both providers, so it also works in the
    // InMemory tests. It is used on purpose in one place only, LayoutService.GetItemAsync; the rest of the code
    // reads navigations after Include, through Select or with AsNoTracking, so it sends no hidden queries.
    o.UseLazyLoadingProxies();
});

// Global error handling: AddProblemDetails registers the built-in ProblemDetails services,
// AddExceptionHandler registers our handler that turns exceptions into ProblemDetails answers.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Options pattern: binds the "Layout" configuration section to LayoutOptions; services receive it as
// IOptions<LayoutOptions> (registered as a singleton by the framework).
builder.Services.Configure<LayoutOptions>(builder.Configuration.GetSection(LayoutOptions.SectionName));

// Registers services WRITTEN BY THE DEVELOPER (this application's own classes) in the DI container:
// "when ICatalogService is requested, create CatalogService". The lifetime is chosen here explicitly:
// Scoped, one instance per HTTP request, like the AppDbContext they use.
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<ILayoutService, LayoutService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Transient: a new instance every time it is requested. It works, because the factory has no state and is very light.
// Singleton would be more correct here (no state, no dependencies, safe for parallel requests, one instance is enough);
// Transient is used on purpose to show all three lifetimes in the project (see README, section IoC container).
builder.Services.AddTransient<IMovableFactory, MovableFactory>();

// Builds the application: after this point the DI container is fixed and no services can be added.
var app = builder.Build();

// Prepares the database at startup when the Database:MigrateOnStartup flag is on.
// MySQL gets the pending EF Core migrations; the InMemory database has no migrations,
// so it is created from the model, and EnsureCreated also inserts the HasData seed.
// AppDbContext is a scoped service, so it is taken from a scope created just for this call.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.IsRelational())
    {
        await db.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
    }
    else
    {
        await db.Database.EnsureCreatedAsync(app.Lifetime.ApplicationStopping);
    }
}

// Request pipeline (middleware), in this order: exception handler, Swagger (by flag), static files, endpoints.
//
// The exception handler goes first: a middleware catches exceptions only from the layers added after it,
// so it must wrap all of them to turn any exception into a ProblemDetails answer (GlobalExceptionHandler).
app.UseExceptionHandler();

// Swagger is turned on by the configuration flag, not by the environment name:
// UseSwagger serves the OpenAPI document at /swagger/v1/swagger.json,
// UseSwaggerUI serves the interactive Swagger UI page at /swagger.
if (app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// The demo page from wwwroot/ (index.html, style.css, app.js) on the same address as the API, so no CORS is needed.
// UseDefaultFiles turns a request for "/" into "/index.html"; UseStaticFiles then serves the file.
app.UseDefaultFiles();
app.UseStaticFiles();

// Endpoints. GET /health is a liveness check: it answers 200 {"status":"ok"} while the application is running.
// WithTags groups the endpoint under "System" in Swagger UI.
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithTags("System");

// Resource endpoints, one extension method per resource (Endpoints/).
app.MapCatalogEndpoints();
app.MapLayoutEndpoints();
app.MapReportEndpoints();

// Starts the web server and blocks until the application is stopped (Ctrl+C or container stop).
app.Run();
