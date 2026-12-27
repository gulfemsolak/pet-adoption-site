using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Core.Authorization;
using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Placements;

public class FinalizePageTests
{
    [Fact]
    public async Task Get_FinalizePage_ReturnsFormAndStatusBadges()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/Placements/Finalize");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Finalize placement", html);
        Assert.Contains("status-badge confirmed", html);
        Assert.Contains("status-badge error", html);
        Assert.Contains("name=\"Input.AnimalId\"", html);
    }

    [Fact]
    public async Task Post_SecondFinalizeForSameAnimal_ShowsErrorBadge()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("text/html"));

        var animalId = Guid.NewGuid();
        var firstApp = Guid.NewGuid();
        var secondApp = Guid.NewGuid();
        var reviews = factory.Services.GetRequiredService<IPrePlacementReviewStore>();
        foreach (var applicationId in new[] { firstApp, secondApp })
        {
            reviews.Save(new PrePlacementReviewRecord(
                applicationId,
                PrePlacementReviewOutcome.Cleared,
                Role.Staff,
                "Final check passed.",
                DateTimeOffset.UtcNow));
        }

        await PostFinalizeAsync(client, animalId, firstApp, seedApproval: true);
        using var second = await PostFinalizeAsync(
            client,
            animalId,
            secondApp,
            seedApproval: true);
        var html = await second.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Contains("already has a confirmed placement", html);
        Assert.Contains("status-badge error", html);
    }

    private static async Task<HttpResponseMessage> PostFinalizeAsync(
        HttpClient client,
        Guid animalId,
        Guid applicationId,
        bool seedApproval)
    {
        using var get = await client.GetAsync("/Placements/Finalize");
        var page = await get.Content.ReadAsStringAsync();
        var token = ExtractAntiForgeryToken(page);

        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Input.AnimalId"] = animalId.ToString(),
            ["Input.ApplicationId"] = applicationId.ToString(),
            ["Input.SeedApproval"] = seedApproval ? "true" : "false",
            ["Input.ApprovalReason"] = "Fault-injection UI check",
            ["__RequestVerificationToken"] = token
        });

        return await client.PostAsync("/Placements/Finalize", content);
    }

    private static string ExtractAntiForgeryToken(string html)
    {
        var match = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"",
            RegexOptions.CultureInvariant);
        Assert.True(match.Success, "Anti-forgery token missing from finalize page.");
        return match.Groups[1].Value;
    }
}
