using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FurnitureConfigurator3D.Api.Dtos;

namespace FurnitureConfigurator3D.Tests.Api;

// Integration tests of the layout endpoints (/api/layouts): list, details, create with validation, delete.
// They use the shared ApiFactory (see its comment): the database is chosen by appsettings.Testing.json and is shared
// by the tests, so they do not depend on the order of execution and never delete the demo layout with id 1.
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
}
