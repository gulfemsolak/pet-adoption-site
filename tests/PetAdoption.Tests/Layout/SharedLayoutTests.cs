using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PetAdoption.Tests.Layout;

public class SharedLayoutTests
{
    private const string AccessCode = "test-only-layout-access-code";

    private static readonly string[] MenuLabels =
        ["Animals", "Apply", "Staff Review", "Placements", "Dashboard"];

    // DEF-006: the dashboard is staff-only, so its layout is checked after a real staff sign-in.
    private static readonly HashSet<string> StaffOnlyPaths = ["/Dashboard"];

    [Theory]
    [InlineData("/Animals")]
    [InlineData("/Applications/Submit")]
    [InlineData("/Placements/Finalize")]
    [InlineData("/Dashboard")]
    public async Task Page_RendersSharedHeaderMenuAndFooter(string path)
    {
        await using var factory = CreateFactory();
        using var client = await CreateClientFor(factory, path);

        using var response = await client.GetAsync(path);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("class=\"site-header\"", html);
        Assert.Contains("aria-label=\"Main menu\"", html);
        foreach (var label in MenuLabels)
        {
            Assert.Contains($">{label}</a>", html);
        }

        Assert.Contains("class=\"site-footer\"", html);
        Assert.Contains("Fake data only", html);
    }

    [Theory]
    [InlineData("/Animals", "Animals")]
    [InlineData("/Applications/Submit", "Apply")]
    [InlineData("/Placements/Finalize", "Placements")]
    [InlineData("/Dashboard", "Dashboard")]
    public async Task Page_MarksItsOwnMenuItemAsCurrent(string path, string label)
    {
        await using var factory = CreateFactory();
        using var client = await CreateClientFor(factory, path);

        var html = await client.GetStringAsync(path);

        Assert.Matches(
            $"<a [^>]*class=\"active\" aria-current=\"page\"[^>]*>{Regex.Escape(label)}</a>",
            html);
        Assert.Single(
            html.Split("aria-current=\"page\"").Skip(1));
    }

    private static WebApplicationFactory<Program> CreateFactory() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ApplicationReview:AccessCode", AccessCode));

    private static async Task<HttpClient> CreateClientFor(WebApplicationFactory<Program> factory, string path)
    {
        var client = factory.CreateClient();
        if (!StaffOnlyPaths.Contains(path))
        {
            return client;
        }

        var signInPage = await client.GetStringAsync("/Applications/StaffSignIn");
        var token = Regex.Match(signInPage, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(token.Success, "The sign-in form should include an antiforgery token.");
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["AccessCode"] = AccessCode,
            ["__RequestVerificationToken"] = token.Groups[1].Value
        });
        using var signIn = await client.PostAsync("/Applications/StaffSignIn", form);
        signIn.EnsureSuccessStatusCode();
        Assert.Equal("/Applications/Review", signIn.RequestMessage?.RequestUri?.AbsolutePath);
        return client;
    }

    [Fact]
    public async Task StaffReview_WithoutSignIn_StillRedirectsToStaffSignIn()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        using var response = await client.GetAsync("/Applications/Review");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains(
            "/Applications/StaffSignIn",
            response.Headers.Location?.OriginalString);
    }
}
