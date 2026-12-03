using System.Net;

namespace FurnitureConfigurator3D.Tests.Api;

// Integration tests of the demo page: the API serves index.html at "/" and the files style.css and app.js
// from wwwroot (UseDefaultFiles + UseStaticFiles). They use the shared ApiFactory.
public sealed class StaticPageTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // HTTP client connected to the Api started by ApiFactory.
    private readonly HttpClient _client = factory.CreateClient();

    // GET / answers 200 with an HTML page whose title is "FurnitureConfigurator3D API demo"
    // (UseDefaultFiles turns "/" into "/index.html").
    [Fact]
    public async Task Root_ReturnsHtmlWithTitle()
    {
        HttpResponseMessage response = await _client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("FurnitureConfigurator3D API demo", await response.Content.ReadAsStringAsync());
    }

    // The script and the styles of the page are served (200).
    [Theory]
    [InlineData("/app.js")]
    [InlineData("/style.css")]
    public async Task StaticFiles_AreServed(string path)
    {
        HttpResponseMessage response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
