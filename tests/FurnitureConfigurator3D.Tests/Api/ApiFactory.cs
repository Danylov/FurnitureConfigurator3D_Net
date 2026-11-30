using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FurnitureConfigurator3D.Tests.Api;

// WHY THIS CLASS EXISTS
// To test the Api the way a client uses it: send real HTTP requests (GET /api/catalog/...) and check
// the responses, with all layers working together (routing, DI, services, EF Core, JSON).
// All Api tests of the project use it: catalog (commit 11), layouts and items (12, 13), error handling (14),
// moving items (15), loading strategies (18–20) and the static page (21).
//
// HOW IT WORKS
// WebApplicationFactory<Program> runs the real Program.cs inside the test process; requests go through
// an in-memory TestServer (no network, no port), and factory.CreateClient() returns an HttpClient for it.
// The only thing this class does is select the "Testing" environment. Everything else comes from
// appsettings.Testing.json, just like Development settings come from appsettings.Development.json:
//   - Database:Provider = InMemory: the tests use an in-memory database, no Docker or MySQL is needed;
//     set it to MySql (or the environment variable Database__Provider=MySql) to test against a real MySQL
//     in the separate database furnitureconfigurator3d_tests, so the working data is not touched
//     (start MySQL first: docker compose up -d db). Its connection string uses the root user: the lab user
//     may only access the working database, while the migration has to create the test database;
//   - Database:MigrateOnStartup = true: the application prepares the database at startup
//     (InMemory is created with the seed data, MySQL gets the migrations).
//
// HOW TO USE (example: ApiTests.cs)
//     public sealed class MyTests(ApiFactory factory) : IClassFixture<ApiFactory>
//     {
//         private readonly HttpClient _client = factory.CreateClient();
//     }
// xUnit creates one ApiFactory per test class by reflection, passes it to the constructor and disposes it
// after the last test; all tests of the class share one database. Run with plain "dotnet test".
//
// LIMITATIONS OF InMemory
// It is not a stub: the services and EF Core queries are real, only the storage is in memory. But it is not MySQL:
// no SQL is executed, relational constraints are not enforced and there are no views. Features that depend on
// them (the SQL view report of commit 17, SQL command counts of commits 18–20) need the MySql provider.

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    // Runs the application in the "Testing" environment, so appsettings.Testing.json is loaded.
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }
}
