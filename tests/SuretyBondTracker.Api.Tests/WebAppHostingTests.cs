using System.Net;
using Microsoft.AspNetCore.Hosting;

namespace SuretyBondTracker.Api.Tests;

/// <summary>Checks how the API serves the Angular app, using a small stand-in for the built files.</summary>
public sealed class WebAppHostingTests : IntegrationTest, IDisposable
{
    private const string IndexHtml = "<app-root></app-root>";

    private readonly DirectoryInfo _webRoot = Directory.CreateTempSubdirectory("bond-tracker-web-");
    private readonly HttpClient _client;

    public WebAppHostingTests(BondApiFactory factory) : base(factory)
    {
        File.WriteAllText(Path.Combine(_webRoot.FullName, "index.html"), IndexHtml);
        File.WriteAllText(Path.Combine(_webRoot.FullName, "main.js"), "// app");
        _client = factory.WithWebHostBuilder(builder => builder.UseWebRoot(_webRoot.FullName)).CreateClient();
    }

    public void Dispose() => _webRoot.Delete(recursive: true);

    [Theory]
    [InlineData("/")]
    [InlineData("/report")]
    [InlineData("/bonds/new")]
    public async Task PageAddress_ReturnsIndexHtml(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(IndexHtml, await response.Content.ReadAsStringAsync());
        Assert.True(response.Headers.CacheControl?.NoCache);
    }

    [Fact]
    public async Task ScriptFile_IsServed()
    {
        var response = await _client.GetAsync("/main.js");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/javascript", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/api/unknown")]
    [InlineData("/missing.js")]
    public async Task UnknownApiAddressOrFile_ReturnsNotFound(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
