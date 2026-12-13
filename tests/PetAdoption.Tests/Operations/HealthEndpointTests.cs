using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PetAdoption.Tests.Operations;

/// <summary>
/// PET-7 / OPS-02: /health tells whether the app is running and which
/// version (commit SHA) is deployed, so a deployment can be tied to a commit.
/// </summary>
public class HealthEndpointTests
{
    [Fact]
    public async Task Health_ReturnsOkStatusAndAVersion()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("ok", body.GetProperty("status").GetString());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("version").GetString()));
    }

    [Fact]
    public async Task Health_ReportsTheConfiguredAppVersion()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("APP_VERSION", "test-sha-123"));
        using var client = factory.CreateClient();

        var body = await client.GetFromJsonAsync<JsonElement>("/health");

        Assert.Equal("ok", body.GetProperty("status").GetString());
        Assert.Equal("test-sha-123", body.GetProperty("version").GetString());
    }
}
