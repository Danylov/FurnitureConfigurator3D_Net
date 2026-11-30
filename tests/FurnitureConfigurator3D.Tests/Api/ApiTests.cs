using System.Net;
using System.Text.Json;
using FurnitureConfigurator3D.Api.Dtos;

namespace FurnitureConfigurator3D.Tests.Api;

// Integration tests of the health and catalog endpoints: real HTTP requests to the Api started inside the test
// process by ApiFactory. The database is chosen by appsettings.Testing.json: InMemory by default,
// MySQL with Database__Provider=MySql (see ApiFactory and README, section Tests).
// Why: the Core unit tests do not cover routes, services, EF Core queries and JSON responses. These tests catch
// mistakes there (a route conflict, a broken filter, a missing Include, 200 instead of 404) on every "dotnet test",
// instead of checking by hand in Swagger on MySQL.
// The database is shared by all tests, so they do not depend on the order of execution or on exact record counts.
public sealed class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // HTTP client connected to the Api started by ApiFactory.
    private readonly HttpClient _client = factory.CreateClient();

    // GET /health answers 200 with {"status":"ok"}.
    [Fact]
    public async Task Health_Returns200AndOkStatus()
    {
        HttpResponseMessage response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("ok", body.GetProperty("status").GetString());
    }

    // GET /api/catalog returns at least the six seeded items, including "Oak chair".
    [Fact]
    public async Task GetCatalog_ContainsSeededItems()
    {
        List<CatalogItemDto>? items = await _client.GetFromJsonAsync<List<CatalogItemDto>>("/api/catalog");

        Assert.NotNull(items);
        Assert.True(items.Count >= 6);
        Assert.Contains(items, i => i.Name == "Oak chair");
    }

    // GET /api/catalog/{id} for a missing id answers 404.
    [Fact]
    public async Task GetCatalogItem_Unknown_Returns404()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/catalog/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // GET /api/catalog/categories returns the three seeded categories.
    [Fact]
    public async Task GetCategories_ReturnsThree()
    {
        List<CategoryDto>? categories = await _client.GetFromJsonAsync<List<CategoryDto>>("/api/catalog/categories");

        Assert.NotNull(categories);
        Assert.Equal(3, categories.Count);
    }

    // GET /api/catalog/categories/3 returns "Lamps" with its items read through Category.Items.
    [Fact]
    public async Task GetCategory_Lamps_ReturnsItsItems()
    {
        CategoryDetailsDto? category = await _client.GetFromJsonAsync<CategoryDetailsDto>("/api/catalog/categories/3");

        Assert.NotNull(category);
        Assert.Equal("Lamps", category.Name);
        Assert.Contains(category.Items, i => i.Name == "Floor lamp");
        Assert.Contains(category.Items, i => i.Name == "Desk lamp");
    }

    // GET /api/catalog/categories/{id} for a missing id answers 404.
    [Fact]
    public async Task GetCategory_Unknown_Returns404()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/catalog/categories/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // GET /api/catalog/1/placements shows both seeded oak chairs (placed items 2 and 3) in "Demo room",
    // read through CatalogItem.PlacedItems and PlacedItem.Layout.
    [Fact]
    public async Task GetPlacements_OakChair_ReturnsDemoRoomPlacements()
    {
        CatalogItemPlacementsDto? result = await _client.GetFromJsonAsync<CatalogItemPlacementsDto>("/api/catalog/1/placements");

        Assert.NotNull(result);
        Assert.Contains(result.Placements, p => p is { PlacedItemId: 2, LayoutName: "Demo room" });
        Assert.Contains(result.Placements, p => p is { PlacedItemId: 3, LayoutName: "Demo room" });
    }

    // GET /api/catalog/{id}/placements for a missing catalog item answers 404.
    [Fact]
    public async Task GetPlacements_Unknown_Returns404()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/catalog/9999/placements");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
