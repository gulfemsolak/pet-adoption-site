using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Core.Applications;

namespace PetAdoption.Tests.Acceptance;

/// <summary>
/// PET-78 / NEW-14 — three CI acceptance scenarios for the main workflow.
/// Requirement links: APP-UR-01, APP-SR-03, AUTH-SR-02, PLC-UR-01, PLC-SR-01, PLC-SR-02.
/// </summary>
public sealed class MainWorkflowAcceptanceTests : IDisposable
{
    private const string AvailableAnimalId = "baf598c3-705b-4019-b5cd-aee6b051a283";
    private const string AccessCode = "test-only-staff-access-code";
    private readonly DirectoryInfo directory =
        Directory.CreateTempSubdirectory("pet-adoption-acceptance-");

    /// <summary>
    /// Scenario 1 — apply → review → approve → pre-placement review → place.
    /// Requirements: APP-UR-01, APP-SR-03, PLC-UR-01, PLC-SR-01, PLC-SR-04.
    /// </summary>
    [Fact]
    public async Task Scenario_ApplyReviewApprovePlace_ConfirmsPlacement()
    {
        await using var factory = CreateFactory();
        using var applicant = CreateClient(factory);
        using var staff = CreateClient(factory);

        var applicationId = await SubmitApplicationAsync(
            applicant,
            AvailableAnimalId,
            "applicant-happy@example.test",
            "Ready home for a calm companion.");

        await SignInStaffAsync(staff);
        await StartReviewAsync(staff, applicationId);
        await ApproveAsync(staff, applicationId, "Home check passed.");
        await ClearForPlacementAsync(staff, applicationId);

        using var place = await applicant.PostAsJsonAsync(
            "/api/placements",
            new FinalizeRequest(Guid.Parse(AvailableAnimalId), applicationId));
        var body = await place.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Created, place.StatusCode);
        Assert.Equal("Confirmed", body.GetProperty("status").GetString());
        Assert.Equal(
            applicationId,
            body.GetProperty("applicationId").GetGuid());
        Assert.Equal(
            "Approved",
            Assert.Single(
                factory.Services.GetRequiredService<IApplicationStore>().Applications)
                .Status);
    }

    /// <summary>
    /// Scenario 2 — competing placements for one animal.
    /// Requirements: PLC-SR-02, PLC-NFR-01.
    /// </summary>
    [Fact]
    public async Task Scenario_CompetingPlacement_SecondRequestConflicts()
    {
        await using var factory = CreateFactory();
        using var firstApplicant = CreateClient(factory);
        using var secondApplicant = CreateClient(factory);
        using var staff = CreateClient(factory);

        var firstApp = await SubmitApplicationAsync(
            firstApplicant,
            AvailableAnimalId,
            "first@example.test",
            "First household.");
        var secondApp = await SubmitApplicationAsync(
            secondApplicant,
            AvailableAnimalId,
            "second@example.test",
            "Second household.");

        await SignInStaffAsync(staff);
        await StartReviewAsync(staff, firstApp);
        await ApproveAsync(staff, firstApp, "First approved.");
        await ClearForPlacementAsync(staff, firstApp);
        await StartReviewAsync(staff, secondApp);
        await ApproveAsync(staff, secondApp, "Second approved.");
        await ClearForPlacementAsync(staff, secondApp);

        using var winner = await firstApplicant.PostAsJsonAsync(
            "/api/placements",
            new FinalizeRequest(Guid.Parse(AvailableAnimalId), firstApp));
        using var loser = await secondApplicant.PostAsJsonAsync(
            "/api/placements",
            new FinalizeRequest(Guid.Parse(AvailableAnimalId), secondApp));
        var loserBody = await loser.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Created, winner.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, loser.StatusCode);
        Assert.Equal(
            "duplicate_placement",
            loserBody.GetProperty("code").GetString());
    }

    /// <summary>
    /// Scenario 3 — unauthorized decision attempt.
    /// Requirements: AUTH-SR-02, AUTH-UR-01.
    /// </summary>
    [Fact]
    public async Task Scenario_UnauthorizedDecision_IsDeniedAndLeavesStatusUnchanged()
    {
        await using var factory = CreateFactory();
        using var applicant = CreateClient(factory);

        var applicationId = await SubmitApplicationAsync(
            applicant,
            AvailableAnimalId,
            "applicant-denied@example.test",
            "Hoping to adopt.");

        using var denied = await PostHandlerAsync(
            applicant,
            $"/Applications/Status/{applicationId}",
            new Dictionary<string, string>
            {
                ["DecisionReason"] = "Self-approval attempt."
            },
            "Approve");

        Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
        Assert.Equal(
            "Submitted",
            Assert.Single(
                factory.Services.GetRequiredService<IApplicationStore>().Applications)
                .Status);
    }

    public void Dispose()
    {
        var db = Path.Combine(directory.FullName, "applications.db");
        if (File.Exists(db))
        {
            File.Delete(db);
        }

        directory.Delete(recursive: true);
    }

    private WebApplicationFactory<Program> CreateFactory() =>
        new AcceptanceFactory(Path.Combine(directory.FullName, "applications.db"));

    private static HttpClient CreateClient(WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

    private static async Task<Guid> SubmitApplicationAsync(
        HttpClient client,
        string animalId,
        string email,
        string reason)
    {
        using var response = await PostHandlerAsync(
            client,
            "/Applications/Submit",
            new Dictionary<string, string>
            {
                ["Input.AnimalId"] = animalId,
                ["Input.ContactEmail"] = email,
                ["Input.Reason"] = reason
            });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = Assert.IsType<Uri>(response.Headers.Location);
        Assert.StartsWith("/Applications/Confirmation/", location.OriginalString);
        return Guid.Parse(location.OriginalString.Split('/').Last());
    }

    private static async Task SignInStaffAsync(HttpClient client)
    {
        using var response = await PostHandlerAsync(
            client,
            "/Applications/StaffSignIn",
            new Dictionary<string, string> { ["AccessCode"] = AccessCode });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static async Task StartReviewAsync(HttpClient staff, Guid applicationId)
    {
        using var response = await PostHandlerAsync(
            staff,
            $"/Applications/Status/{applicationId}",
            [],
            "StartReview");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static async Task ApproveAsync(
        HttpClient staff,
        Guid applicationId,
        string reason)
    {
        using var response = await PostHandlerAsync(
            staff,
            $"/Applications/Status/{applicationId}",
            new Dictionary<string, string> { ["DecisionReason"] = reason },
            "Approve");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static async Task ClearForPlacementAsync(HttpClient staff, Guid applicationId)
    {
        using var response = await PostHandlerAsync(
            staff,
            $"/Applications/Status/{applicationId}",
            new Dictionary<string, string>
            {
                ["ReviewOutcome"] = "Cleared",
                ["ReviewReason"] = "Final check passed."
            },
            "RecordReview");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static async Task<HttpResponseMessage> PostHandlerAsync(
        HttpClient client,
        string path,
        Dictionary<string, string> fields,
        string? handler = null)
    {
        using var page = await client.GetAsync(path);
        page.EnsureSuccessStatusCode();
        var token = ReadToken(await page.Content.ReadAsStringAsync());
        fields["__RequestVerificationToken"] = token;
        using var form = new FormUrlEncodedContent(fields);
        var target = handler is null ? path : $"{path}?handler={handler}";
        return await client.PostAsync(target, form);
    }

    private static string ReadToken(string html)
    {
        var token = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(token.Success, "Expected antiforgery token on page.");
        return token.Groups[1].Value;
    }

    private sealed record FinalizeRequest(Guid AnimalId, Guid ApplicationId);

    private sealed class AcceptanceFactory(string databasePath)
        : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ApplicationStorage:Path", databasePath);
            // PET-62: keep the store empty; fake seed data is tested in Seed/FakeDataSeederTests.
            builder.UseSetting("SeedData:Enabled", "false");
            builder.UseSetting("ApplicationReview:AccessCode", AccessCode);
            builder.ConfigureTestServices(services =>
                services.AddDataProtection().UseEphemeralDataProtectionProvider());
        }
    }
}
