using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace PetAdoption.Tests.Operations;

/// <summary>
/// PET-7 / OPS-02: errors are logged with method, path and trace id, but
/// never with applicant names, emails, query strings or form fields.
/// </summary>
public sealed class ErrorLoggingTests : IDisposable
{
    private const string FakeEmail = "ada.logging@example.com";
    private const string FakeName = "Test Applicant Ada";
    private const string ThrowPath = "/__test/throw";
    private const string AvailableAnimalId = "baf598c3-705b-4019-b5cd-aee6b051a283";

    private readonly DirectoryInfo directory =
        Directory.CreateTempSubdirectory("pet-adoption-logging-");
    private readonly CapturingLoggerProvider logs = new();

    [Fact]
    public async Task UnhandledError_ReturnsProblemDetailsAndLogsTraceIdWithoutPersonalData()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        await SubmitFakeApplicationAsync(client);
        using var response = await client.GetAsync(
            $"{ThrowPath}?email={Uri.EscapeDataString(FakeEmail)}&name={Uri.EscapeDataString(FakeName)}");
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var traceId = problem.GetProperty("traceId").GetString();
        Assert.False(string.IsNullOrWhiteSpace(traceId));

        var errorLines = logs.Lines.Where(line => line.Contains(ThrowPath) && line.StartsWith("Error")).ToArray();
        Assert.Contains(errorLines, line => line.Contains(traceId!) && line.Contains("GET"));
        AssertNoPersonalData(logs.AllText);
    }

    [Fact]
    public async Task Requests_AreLoggedWithMethodPathStatusAndDurationOnly()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        await SubmitFakeApplicationAsync(client);
        using var response = await client.GetAsync($"/Animals?search={Uri.EscapeDataString(FakeEmail)}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(
            logs.Lines,
            line => Regex.IsMatch(line, @"HTTP GET /Animals responded 200 in \d+(\.\d+)? ms"));
        Assert.Contains(
            logs.Lines,
            line => Regex.IsMatch(line, @"HTTP POST /Applications/Submit responded 302 in \d+(\.\d+)? ms"));
        AssertNoPersonalData(logs.AllText);
    }

    public void Dispose()
    {
        logs.Dispose();
        directory.Delete(recursive: true);
    }

    private static void AssertNoPersonalData(string logText)
    {
        Assert.NotEmpty(logText);
        Assert.DoesNotContain(FakeEmail, logText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Uri.EscapeDataString(FakeEmail), logText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(FakeName, logText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Test%20Applicant", logText, StringComparison.OrdinalIgnoreCase);
    }

    private static async Task SubmitFakeApplicationAsync(HttpClient client)
    {
        using var page = await client.GetAsync("/Applications/Submit");
        var html = await page.Content.ReadAsStringAsync();
        var token = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Input.AnimalId"] = AvailableAnimalId,
            ["Input.ContactEmail"] = FakeEmail,
            ["Input.Reason"] = $"{FakeName}: fake application for the logging test.",
            ["__RequestVerificationToken"] = token
        });
        using var response = await client.PostAsync("/Applications/Submit", form);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private WebApplicationFactory<Program> CreateFactory() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            // Production: the exception handler (not the developer page) is active.
            builder.UseEnvironment("Production");
            builder.UseSetting("ApplicationStorage:Path", Path.Combine(directory.FullName, "applications.db"));
            builder.ConfigureLogging(logging => logging.AddProvider(logs));
            builder.ConfigureTestServices(services =>
            {
                services.AddDataProtection().UseEphemeralDataProtectionProvider();
                services.AddSingleton<IStartupFilter, ThrowingEndpointStartupFilter>();
            });
        });

    /// <summary>Adds a test-only path after the app pipeline that always fails.</summary>
    private sealed class ThrowingEndpointStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.Run(context => context.Request.Path == ThrowPath
                ? throw new InvalidOperationException("Simulated failure for PET-7 logging test.")
                : Task.CompletedTask);
        };
    }
}
