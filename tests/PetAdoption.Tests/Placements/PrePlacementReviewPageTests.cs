using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Core;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Authorization;
using PetAdoption.Core.Decisions;
using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Placements;

/// <summary>PET-21: staff record the review on the status page; placement explains a missing one.</summary>
public sealed class PrePlacementReviewPageTests : IDisposable
{
    private const string AccessCode = "test-only-review-access-code";
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("pet-adoption-review-");

    [Fact]
    public async Task StaffRecordsReview_ThenPlacementIsConfirmed()
    {
        await using var factory = CreateFactory();
        var application = AddApplication(factory, approve: true);
        using var staff = await SignInAsStaff(factory);
        var path = $"/Applications/Status/{application.Id}";

        using var blocked = await Finalize(staff, application);
        Assert.Contains("pre-placement review", await blocked.Content.ReadAsStringAsync());

        using var recorded = await Submit(staff, path, Review("Cleared", "Test reason: final visit passed"), "RecordReview");
        Assert.Equal(HttpStatusCode.Redirect, recorded.StatusCode);

        using var status = await staff.GetAsync(path);
        var html = await status.Content.ReadAsStringAsync();
        Assert.Contains("Cleared", html);
        Assert.Contains("Test reason: final visit passed", html);
        var entry = Assert.Single(factory.Services.GetRequiredService<ApplicationHistoryService>()
            .GetHistory(application.Id.ToString("D"), "Staff"));
        Assert.Equal("Pre-placement review: Cleared", entry.Decision);
        Assert.Equal("Test reason: final visit passed", entry.Reason);

        using var placed = await Finalize(staff, application);
        Assert.Contains("Placement confirmed for animal", await placed.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task NotClearedReview_BlocksPlacementWithExplanation()
    {
        await using var factory = CreateFactory();
        var application = AddApplication(factory, approve: true);
        using var staff = await SignInAsStaff(factory);

        using var recorded = await Submit(
            staff, $"/Applications/Status/{application.Id}", Review("NotCleared", "Test reason: unsafe balcony"), "RecordReview");
        Assert.Equal(HttpStatusCode.Redirect, recorded.StatusCode);

        using var blocked = await Finalize(staff, application);
        Assert.Contains("Not Cleared", await blocked.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("", "Test reason", "A review outcome is required.")]
    [InlineData("Cleared", "  ", "A review reason is required.")]
    public async Task InvalidReview_ShowsMessageAndStoresNothing(string outcome, string reason, string message)
    {
        await using var factory = CreateFactory();
        var application = AddApplication(factory, approve: true);
        using var staff = await SignInAsStaff(factory);

        using var response = await Submit(
            staff, $"/Applications/Status/{application.Id}", Review(outcome, reason), "RecordReview");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(message, await response.Content.ReadAsStringAsync());
        Assert.Null(Reviews(factory).GetLatest(application.Id));
    }

    [Fact]
    public async Task ReviewBeforeApproval_IsRejected()
    {
        await using var factory = CreateFactory();
        var application = AddApplication(factory, approve: false);
        using var staff = await SignInAsStaff(factory);

        using var response = await Submit(
            staff, $"/Applications/Status/{application.Id}", Review("Cleared", "Test reason: too early"), "RecordReview");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Null(Reviews(factory).GetLatest(application.Id));
    }

    [Fact]
    public async Task ApplicantCannotRecordReviewOrSeeTheForm()
    {
        await using var factory = CreateFactory();
        using var applicant = CreateClient(factory);
        using var receipt = await Submit(applicant, "/Applications/Submit", new()
        {
            ["Input.AnimalId"] = "baf598c3-705b-4019-b5cd-aee6b051a283",
            ["Input.ContactEmail"] = "test.applicant.ece@example.com",
            ["Input.Reason"] = "Test reason: quiet flat."
        });
        Assert.Equal(HttpStatusCode.Redirect, receipt.StatusCode);
        var application = Assert.Single(factory.Services.GetRequiredService<IApplicationStore>().Applications);
        Approve(factory, application);
        var path = $"/Applications/Status/{application.Id}";

        using var page = await applicant.GetAsync(path);
        Assert.DoesNotContain("ReviewOutcome", await page.Content.ReadAsStringAsync());
        // The approved page has no form for the applicant, so the token comes from the submit page.
        using var denied = await Submit(
            applicant, path, Review("Cleared", "Test reason: self-clearance"), "RecordReview", "/Applications/Submit");

        Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
        Assert.Null(Reviews(factory).GetLatest(application.Id));
    }

    [Theory]
    [InlineData(null, "review_required")]
    [InlineData(PrePlacementReviewOutcome.NotCleared, "review_not_cleared")]
    public async Task PlacementApi_WithoutClearedReview_ReturnsCodeAndExplanation(
        PrePlacementReviewOutcome? outcome, string expectedCode)
    {
        await using var factory = CreateFactory();
        var application = AddApplication(factory, approve: true);
        if (outcome is { } value)
        {
            Reviews(factory).Save(new PrePlacementReviewRecord(
                application.Id, value, Role.Staff, "Test reason", DateTimeOffset.UtcNow));
        }

        using var client = CreateClient(factory);
        using var response = await client.PostAsJsonAsync(
            "/api/placements", new { application.AnimalId, ApplicationId = application.Id });
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(expectedCode, body.GetProperty("code").GetString());
        Assert.Contains("pre-placement review", body.GetProperty("detail").GetString());
    }

    private static Dictionary<string, string> Review(string outcome, string reason) => new()
    {
        ["ReviewOutcome"] = outcome,
        ["ReviewReason"] = reason
    };

    private static IPrePlacementReviewStore Reviews(WebApplicationFactory<Program> factory) =>
        factory.Services.GetRequiredService<IPrePlacementReviewStore>();

    private static AdoptionApplication AddApplication(WebApplicationFactory<Program> factory, bool approve)
    {
        var application = new AdoptionApplication(
            Guid.NewGuid(), Guid.NewGuid(), "test.applicant@example.com", "Test reason", DateTimeOffset.UtcNow);
        Assert.True(factory.Services.GetRequiredService<IApplicationStore>().TryAdd(application));
        if (approve)
        {
            Approve(factory, application);
        }

        return application;
    }

    private static void Approve(WebApplicationFactory<Program> factory, AdoptionApplication application)
    {
        factory.Services.GetRequiredService<ApplicationWorkflow>()
            .Transition(application, ApplicationStatus.UnderReview);
        factory.Services.GetRequiredService<ApplicationDecisionService>()
            .Approve(application.Id.ToString("D"), Role.Staff, "Test reason: suitable home");
    }

    private static async Task<HttpClient> SignInAsStaff(WebApplicationFactory<Program> factory)
    {
        var staff = CreateClient(factory);
        using var signIn = await Submit(staff, "/Applications/StaffSignIn", new() { ["AccessCode"] = AccessCode });
        Assert.Equal(HttpStatusCode.Redirect, signIn.StatusCode);
        return staff;
    }

    private static Task<HttpResponseMessage> Finalize(HttpClient client, AdoptionApplication application) =>
        Submit(client, "/Placements/Finalize", new()
        {
            ["Input.AnimalId"] = application.AnimalId.ToString(),
            ["Input.ApplicationId"] = application.Id.ToString(),
            ["Input.SeedApproval"] = "false"
        });

    private static async Task<HttpResponseMessage> Submit(
        HttpClient client,
        string path,
        Dictionary<string, string> fields,
        string? handler = null,
        string? tokenPath = null)
    {
        // Staff keep a valid token after sign-in, even on a page without a form.
        using var page = await client.GetAsync(tokenPath ?? (handler is null ? path : "/Placements/Finalize"));
        page.EnsureSuccessStatusCode();
        var token = Regex.Match(
            await page.Content.ReadAsStringAsync(),
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(token.Success, "The form should include an antiforgery token.");
        fields["__RequestVerificationToken"] = token.Groups[1].Value;
        using var form = new FormUrlEncodedContent(fields);
        return await client.PostAsync(handler is null ? path : $"{path}?handler={handler}", form);
    }

    private static HttpClient CreateClient(WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new() { AllowAutoRedirect = false });

    private WebApplicationFactory<Program> CreateFactory() =>
        new ReviewFactory(Path.Combine(directory.FullName, "applications.db"));

    public void Dispose() => directory.Delete(recursive: true);

    private sealed class ReviewFactory(string databasePath) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ApplicationStorage:Path", databasePath);
            builder.UseSetting("SeedData:Enabled", "false");
            builder.UseSetting("ApplicationReview:AccessCode", AccessCode);
            builder.ConfigureTestServices(services =>
                services.AddDataProtection().UseEphemeralDataProtectionProvider());
        }
    }
}
