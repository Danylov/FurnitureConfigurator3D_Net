// Creates the application builder: reads configuration (appsettings.json, appsettings.{Environment}.json,
// environment variables, command-line args), sets up logging and the Kestrel web server.
var builder = WebApplication.CreateBuilder(args);

// Registers services in the DI container.
// AddEndpointsApiExplorer collects metadata about Minimal API endpoints (routes, parameters, tags);
// AddSwaggerGen builds the OpenAPI (Swagger) document from that metadata.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Builds the application: after this point the DI container is fixed and no services can be added.
var app = builder.Build();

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
