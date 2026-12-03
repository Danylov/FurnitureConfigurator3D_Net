using System.Net;
using System.Text.Json;
using FurnitureConfigurator3D.Api.Dtos;

namespace FurnitureConfigurator3D.Tests.Api;

// Integration tests of the layout endpoints (/api/layouts): list, details, create with validation, delete,
// and the items in a layout: add (with all refusals), remove, read with its room and move with position correction.
// They use the shared ApiFactory (see its comment): the database is chosen by appsettings.Testing.json and is shared
// by the tests, so they do not depend on the order of execution and never delete the demo layout with id 1.
// Tests that add items create their own layout first.
// factory: the shared test application; besides creating _client it is used directly in a test
// to start a copy with other settings (WithWebHostBuilder).
public sealed class LayoutTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // HTTP client connected to the Api started by ApiFactory.
    private readonly HttpClient _client = factory.CreateClient();

    // GET /api/layouts/1 returns the seeded demo layout with its four items, one of them the "Dining table".
    [Fact]
    public async Task GetLayout_Seeded_ReturnsFourItems()
    {
        LayoutDetailsDto? layout = await _client.GetFromJsonAsync<LayoutDetailsDto>("/api/layouts/1");

        Assert.NotNull(layout);
        Assert.Equal(4, layout.Items.Count);
        Assert.Contains(layout.Items, i => i.CatalogItemName == "Dining table");
    }

    // POST /api/layouts with an empty name and a 1 m wide room answers 400 with errors for Name and RoomWidth.
    [Fact]
    public async Task PostLayout_InvalidBody_Returns400WithErrors()
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/layouts", new CreateLayoutRequest("", RoomWidth: 1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement errors = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("Name", out _));
        Assert.True(errors.TryGetProperty("RoomWidth", out _));
    }

    // POST /api/layouts with a valid body answers 201 and the Location header points to the new layout.
    [Fact]
    public async Task PostLayout_ValidBody_Returns201()
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/layouts", new CreateLayoutRequest("Test layout"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.StartsWith("/api/layouts/", response.Headers.Location.OriginalString);
    }

    // DELETE /api/layouts/{id} for a missing id answers 404.
    [Fact]
    public async Task DeleteLayout_Unknown_Returns404()
    {
        HttpResponseMessage response = await _client.DeleteAsync("/api/layouts/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Checks that the explicit loading in LayoutService.DeleteAsync works correctly:
    // db.Entry(layout).Collection(l => l.Items).LoadAsync(...) loads the layout's items before the delete,
    // so EF Core deletes them together with the layout (also in the InMemory database, which has no cascade delete).
    // Deleting a layout with an item answers 204, and reading the item afterwards answers 404.
    // Without the explicit loading the item would stay without its room and reading it would fail.
    [Fact]
    public async Task DeleteLayout_WithItems_Returns204AndRemovesItems()
    {
        int layoutId = await CreateLayoutAsync(_client);
        int itemId = await AddDiningTableAsync(_client, layoutId);

        HttpResponseMessage response = await _client.DeleteAsync($"/api/layouts/{layoutId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/layouts/items/{itemId}")).StatusCode);
    }

    // Adding a Dining table (catalog item 3) at (3, 2.5) to a new layout answers 201 with the new item,
    // and the Location header points to GET /api/layouts/items/{itemId}.
    [Fact]
    public async Task AddItem_ValidRequest_Returns201()
    {
        int layoutId = await CreateLayoutAsync(_client);

        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/api/layouts/{layoutId}/items", new AddPlacedItemRequest(3, 3f, 2.5f));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        PlacedItemDto? item = await response.Content.ReadFromJsonAsync<PlacedItemDto>();
        Assert.NotNull(item);
        Assert.Equal("Dining table", item.CatalogItemName);
        Assert.Equal($"/api/layouts/items/{item.Id}", response.Headers.Location?.OriginalString);
    }

    // Adding a catalog item that does not exist answers 400 with an error for CatalogItemId.
    [Fact]
    public async Task AddItem_UnknownCatalogItem_Returns400WithCatalogItemIdKey()
    {
        int layoutId = await CreateLayoutAsync(_client);

        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/api/layouts/{layoutId}/items", new AddPlacedItemRequest(9999, 3f, 2.5f));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadErrorsAsync(response)).TryGetProperty("CatalogItemId", out _));
    }

    // Adding an item to a layout that does not exist answers 404.
    [Fact]
    public async Task AddItem_UnknownLayout_Returns404()
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/api/layouts/9999/items", new AddPlacedItemRequest(3, 3f, 2.5f));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Adding an item at (9, 9) in a 6 × 5 room answers 400 with an error for Target.
    [Fact]
    public async Task AddItem_OutsideRoom_Returns400WithTargetKey()
    {
        int layoutId = await CreateLayoutAsync(_client);

        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/api/layouts/{layoutId}/items", new AddPlacedItemRequest(3, 9f, 9f));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadErrorsAsync(response)).TryGetProperty("Target", out _));
    }

    // With Layout:MaxItemsPerLayout set to 1, the first item is added (201) and the second is refused (409).
    [Fact]
    public async Task AddItem_LimitReached_Returns409()
    {
        HttpClient client = factory
            .WithWebHostBuilder(b => b.UseSetting("Layout:MaxItemsPerLayout", "1"))
            .CreateClient();
        int layoutId = await CreateLayoutAsync(client);

        HttpResponseMessage first = await client.PostAsJsonAsync(
            $"/api/layouts/{layoutId}/items", new AddPlacedItemRequest(3, 3f, 2.5f));
        HttpResponseMessage second = await client.PostAsJsonAsync(
            $"/api/layouts/{layoutId}/items", new AddPlacedItemRequest(1, 1f, 1f));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    // Removing an item that was just added to a new layout answers 204.
    [Fact]
    public async Task RemoveItem_Existing_Returns204()
    {
        int layoutId = await CreateLayoutAsync(_client);
        HttpResponseMessage added = await _client.PostAsJsonAsync(
            $"/api/layouts/{layoutId}/items", new AddPlacedItemRequest(3, 3f, 2.5f));
        PlacedItemDto? item = await added.Content.ReadFromJsonAsync<PlacedItemDto>();
        Assert.NotNull(item);

        HttpResponseMessage response = await _client.DeleteAsync($"/api/layouts/{layoutId}/items/{item.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    // Checks that the lazy loading in LayoutService.GetItemAsync works correctly:
    // the item is found by FindAsync without Include, and its product (item.CatalogItem) and room (item.Layout)
    // are loaded by EF Core on first access. GET /api/layouts/items/1 returns the seeded Dining table together with
    // its room "Demo room"; without lazy loading both navigations would be null and the request would fail.
    [Fact]
    public async Task GetItem_Seeded_ReturnsItemWithItsLayout()
    {
        PlacedItemLocationDto? location = await _client.GetFromJsonAsync<PlacedItemLocationDto>("/api/layouts/items/1");

        Assert.NotNull(location);
        Assert.Equal("Dining table", location.Item.CatalogItemName);
        Assert.Equal("Demo room", location.LayoutName);
    }

    // GET /api/layouts/items/{itemId} for a missing item answers 404: LayoutService.GetItemAsync stops after FindAsync,
    // before any lazy loading.
    [Fact]
    public async Task GetItem_Unknown_Returns404()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/layouts/items/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Moving an item of a layout that does not exist answers 404 written by GlobalExceptionHandler
    // (the service throws EntityNotFoundException), with the content type application/problem+json.
    [Fact]
    public async Task MoveItem_UnknownLayout_Returns404ProblemJson()
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/api/layouts/9999/items/1/move", new MoveItemRequest(3f, 3f));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    // A 1.6 × 0.9 Dining table moved from (3, 2.5) to (3, 4.5) is 0.05 m from the back wall (Z = 5),
    // so it snaps: its back stands at the wall, the center at Z = 5 - 0.45 = 4.55.
    [Fact]
    public async Task MoveItem_NearWall_SnapsToWall()
    {
        int layoutId = await CreateLayoutAsync(_client);
        int itemId = await AddDiningTableAsync(_client, layoutId);

        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/api/layouts/{layoutId}/items/{itemId}/move", new MoveItemRequest(3f, 4.5f));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        MoveResultDto? result = await response.Content.ReadFromJsonAsync<MoveResultDto>();
        Assert.NotNull(result);
        Assert.Equal(4.55f, result.Z, 1e-3f);
        Assert.True(result.Snapped);
    }

    // Moving an item to (9, 9) in a 6 × 5 room answers 400 with an error for Target.
    [Fact]
    public async Task MoveItem_OutsideRoom_Returns400WithTargetKey()
    {
        int layoutId = await CreateLayoutAsync(_client);
        int itemId = await AddDiningTableAsync(_client, layoutId);

        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/api/layouts/{layoutId}/items/{itemId}/move", new MoveItemRequest(9f, 9f));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadErrorsAsync(response)).TryGetProperty("Target", out _));
    }

    // POST /api/layouts/demo/reset brings the demo layout back: the oak chair (item 2), moved to (2.4, 2.5) before,
    // stands again at its initial point (1.5, 1.0), and the layout has its four items.
    [Fact]
    public async Task ResetDemoLayout_AfterMove_RestoresInitialPositions()
    {
        await _client.PostAsJsonAsync("/api/layouts/1/items/2/move", new MoveItemRequest(2.4f, 2.5f));

        HttpResponseMessage response = await _client.PostAsync("/api/layouts/demo/reset", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        LayoutDetailsDto? layout = await response.Content.ReadFromJsonAsync<LayoutDetailsDto>();
        Assert.NotNull(layout);
        Assert.Equal(4, layout.Items.Count);
        PlacedItemDto chair = Assert.Single(layout.Items, i => i.Id == 2);
        Assert.Equal(1.5f, chair.X, 1e-4f);
        Assert.Equal(1.0f, chair.Z, 1e-4f);
    }

    // Creates a new empty 6 × 5 layout through the API and returns its id, so a test does not change the demo layout.
    private static async Task<int> CreateLayoutAsync(HttpClient client)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/layouts", new CreateLayoutRequest("Test layout"));
        LayoutDto? layout = await response.Content.ReadFromJsonAsync<LayoutDto>();
        return layout!.Id;
    }

    // Adds a Dining table (catalog item 3) at (3, 2.5) to the layout through the API and returns the new item's id.
    private static async Task<int> AddDiningTableAsync(HttpClient client, int layoutId)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync(
            $"/api/layouts/{layoutId}/items", new AddPlacedItemRequest(3, 3f, 2.5f));
        PlacedItemDto? item = await response.Content.ReadFromJsonAsync<PlacedItemDto>();
        return item!.Id;
    }

    // Reads the "errors" dictionary of a 400 ValidationProblem response.
    private static async Task<JsonElement> ReadErrorsAsync(HttpResponseMessage response)
    {
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
    }
}
