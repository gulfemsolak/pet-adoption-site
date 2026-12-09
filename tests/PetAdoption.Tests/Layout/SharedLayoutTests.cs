using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PetAdoption.Tests.Layout;

public class SharedLayoutTests
{
    private static readonly string[] MenuLabels =
        ["Animals", "Apply", "Staff Review", "Placements", "Dashboard"];

    [Theory]
    [InlineData("/Animals")]
    [InlineData("/Applications/Submit")]
    [InlineData("/Placements/Finalize")]
    [InlineData("/Dashboard")]
    public async Task Page_RendersSharedHeaderMenuAndFooter(string path)
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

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
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var html = await client.GetStringAsync(path);

        Assert.Matches(
            $"<a [^>]*class=\"active\" aria-current=\"page\"[^>]*>{Regex.Escape(label)}</a>",
            html);
        Assert.Single(
            html.Split("aria-current=\"page\"").Skip(1));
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
