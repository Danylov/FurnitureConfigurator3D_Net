using FurnitureConfigurator3D.Api.Data;
using Microsoft.EntityFrameworkCore;

// Creates the application builder: reads configuration (appsettings.json, appsettings.{Environment}.json,
// environment variables, command-line args), sets up logging and the Kestrel web server.
var builder = WebApplication.CreateBuilder(args);

// Registers services in the DI container.
// AddEndpointsApiExplorer collects metadata about Minimal API endpoints (routes, parameters, tags);
// AddSwaggerGen builds the OpenAPI (Swagger) document from that metadata.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core with MySQL. The server version is given explicitly, so dotnet ef does not connect to the database
// to detect it (migrations can be created without a running server).
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(o => o.UseMySql(connectionString, ServerVersion.Parse("8.0.36-mysql")));

// Builds the application: after this point the DI container is fixed and no services can be added.
var app = builder.Build();

// Applies pending EF Core migrations at startup when the Database:MigrateOnStartup flag is on.
// AppDbContext is a scoped service, so it is taken from a scope created just for this call.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
}

// Request pipeline (middleware). Swagger is turned on by the configuration flag, not by the environment name:
// UseSwagger serves the OpenAPI document at /swagger/v1/swagger.json,
// UseSwaggerUI serves the interactive Swagger UI page at /swagger.
if (app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoints. GET /health is a liveness check: it answers 200 {"status":"ok"} while the application is running.
// WithTags groups the endpoint under "System" in Swagger UI.
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithTags("System");

// Starts the web server and blocks until the application is stopped (Ctrl+C or container stop).
app.Run();
