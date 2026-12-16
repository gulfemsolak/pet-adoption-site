using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Core;
using PetAdoption.Core.Applications;

namespace PetAdoption.Tests.Applications;

/// <summary>
/// DEF-007 / SR-HIS-01: every successful staff action on the Application status page
/// (Start review, Approve, Reject) adds one Application History entry; failed actions and
/// an applicant's own withdrawal add none.
/// </summary>
public sealed class ApplicationHistoryRecordingTests : IDisposable
{
    private const string AnimalId = "baf598c3-705b-4019-b5cd-aee6b051a283";
    private const string AccessCode = "test-only-history-access-code";
    private const string NoEntriesText = "No application history entries recorded yet.";
    private static readonly DateTimeOffset FixedNow = new(2026, 12, 15, 10, 30, 0, TimeSpan.Zero);
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("pet-adoption-history-");

    [Fact]
    public async Task RejectWithReason_AddsHistoryEntryWithUserTimeDecisionAndReason()
    {
        await using var factory = CreateFactory();
        var id = await SubmitApplication(factory, "test.applicant.ada@example.com");
        using var staff = await SignInAsStaff(factory);
        var statusPath = $"/Applications/Status/{id:D}";

        using var started = await Submit(staff, statusPath, [], "StartReview");
        Assert.Equal(HttpStatusCode.Redirect, started.StatusCode);
        using var rejected = await Submit(
            staff, statusPath, new() { ["DecisionReason"] = "Test reason: garden too small" }, "Reject");
        Assert.Equal(HttpStatusCode.Redirect, rejected.StatusCode);

        var history = History(factory, id);
        Assert.Collection(
            history,
            entry =>
            {
                Assert.Equal(ApplicationStatus.UnderReview, entry.Decision);
                Assert.Null(entry.Reason);
            },
            entry =>
            {
                Assert.Equal(ApplicationStatus.Rejected, entry.Decision);
                Assert.Equal("Test reason: garden too small", entry.Reason);
                Assert.Equal("Staff", entry.Actor);
                Assert.Equal(FixedNow, entry.Timestamp);
            });

        using var page = await staff.GetAsync($"/Applications/History?applicationId={id:D}");
        page.EnsureSuccessStatusCode();
        var html = await page.Content.ReadAsStringAsync();
        Assert.Contains("Rejected", html);
        Assert.Contains("Test reason: garden too small", html);
        Assert.Contains("2026-12-15 10:30", html);
        Assert.DoesNotContain(NoEntriesText, html);
    }

    [Fact]
    public async Task Approve_AddsApprovedEntry()
    {
        await using var factory = CreateFactory();
        var id = await SubmitApplication(factory, "test.applicant.bora@example.com");
        using var staff = await SignInAsStaff(factory);
        var statusPath = $"/Applications/Status/{id:D}";

        using var started = await Submit(staff, statusPath, [], "StartReview");
        using var approved = await Submit(
            staff, statusPath, new() { ["DecisionReason"] = "Test reason: home check passed" }, "Approve");
        Assert.Equal(HttpStatusCode.Redirect, approved.StatusCode);

        var last = History(factory, id)[^1];
        Assert.Equal(ApplicationStatus.Approved, last.Decision);
        Assert.Equal("Test reason: home check passed", last.Reason);
        Assert.Equal("Staff", last.Actor);
    }

    [Fact]
    public async Task FailedDecision_DoesNotAddEntry()
    {
        await using var factory = CreateFactory();
        var id = await SubmitApplication(factory, "test.applicant.cem@example.com");
        using var staff = await SignInAsStaff(factory);
        var statusPath = $"/Applications/Status/{id:D}";

        using var tooEarly = await Submit(
            staff, statusPath, new() { ["DecisionReason"] = "Test reason: skipped review" }, "Approve");
        Assert.Equal(HttpStatusCode.Conflict, tooEarly.StatusCode);
        Assert.Empty(History(factory, id));

        using var started = await Submit(staff, statusPath, [], "StartReview");
        Assert.Equal(HttpStatusCode.Redirect, started.StatusCode);
        var afterStart = History(factory, id).Count;

        using var noReason = await Submit(staff, statusPath, [], "Reject");
        Assert.Equal(HttpStatusCode.BadRequest, noReason.StatusCode);
        Assert.Equal(afterStart, History(factory, id).Count);
    }

    [Fact]
    public async Task ApplicantWithdraw_DoesNotAddEntryOrFail()
    {
        await using var factory = CreateFactory();
        using var applicant = CreateClient(factory);
        using var receipt = await Submit(applicant, "/Applications/Submit", new()
        {
            ["Input.AnimalId"] = AnimalId,
            ["Input.ContactEmail"] = "test.applicant.dede@example.com",
            ["Input.Reason"] = "Test reason: quiet flat."
        });
        Assert.Equal(HttpStatusCode.Redirect, receipt.StatusCode);
        var id = Assert.Single(factory.Services.GetRequiredService<IApplicationStore>().Applications).Id;

        using var withdrawn = await Submit(applicant, $"/Applications/Status/{id:D}", [], "Withdraw");

        Assert.Equal(HttpStatusCode.Redirect, withdrawn.StatusCode);
        Assert.Equal(ApplicationStatus.Withdrawn, factory.Services.GetRequiredService<IApplicationStore>().Get(id)?.Status);
        Assert.Empty(History(factory, id));
    }

    private static IReadOnlyList<ApplicationHistoryEntry> History(WebApplicationFactory<Program> factory, Guid id) =>
        factory.Services.GetRequiredService<ApplicationHistoryService>().GetHistory(id.ToString("D"), "Staff");

    private static async Task<Guid> SubmitApplication(WebApplicationFactory<Program> factory, string email)
    {
        using var applicant = CreateClient(factory);
        using var receipt = await Submit(applicant, "/Applications/Submit", new()
        {
            ["Input.AnimalId"] = AnimalId,
            ["Input.ContactEmail"] = email,
            ["Input.Reason"] = "Test reason: fake applicant."
        });
        Assert.Equal(HttpStatusCode.Redirect, receipt.StatusCode);
        return Assert.Single(
            factory.Services.GetRequiredService<IApplicationStore>().Applications,
            application => application.ContactEmail == email).Id;
    }

    private static async Task<HttpClient> SignInAsStaff(WebApplicationFactory<Program> factory)
    {
        var staff = CreateClient(factory);
        using var signIn = await Submit(staff, "/Applications/StaffSignIn", new() { ["AccessCode"] = AccessCode });
        Assert.Equal(HttpStatusCode.Redirect, signIn.StatusCode);
        return staff;
    }

    private WebApplicationFactory<Program> CreateFactory() =>
        new HistoryFactory(Path.Combine(directory.FullName, "applications.db"));

    private static HttpClient CreateClient(WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new() { AllowAutoRedirect = false });

    private static async Task<HttpResponseMessage> Submit(
        HttpClient client, string path, Dictionary<string, string> fields, string? handler = null)
    {
        using var page = await client.GetAsync(path);
        page.EnsureSuccessStatusCode();
        var token = Regex.Match(
            await page.Content.ReadAsStringAsync(),
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(token.Success, "The form should include an antiforgery token.");
        fields["__RequestVerificationToken"] = token.Groups[1].Value;
        using var form = new FormUrlEncodedContent(fields);
        return await client.PostAsync(handler is null ? path : $"{path}?handler={handler}", form);
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        directory.Delete(recursive: true);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => FixedNow;
    }

    private sealed class HistoryFactory(string databasePath) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ApplicationStorage:Path", databasePath);
            builder.UseSetting("SeedData:Enabled", "false");
            builder.UseSetting("ApplicationReview:AccessCode", AccessCode);
            builder.ConfigureTestServices(services =>
            {
                services.AddDataProtection().UseEphemeralDataProtectionProvider();
                services.AddSingleton<TimeProvider>(new FixedTimeProvider());
            });
        }
    }
}
