using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Core.Applications;

namespace PetAdoption.Tests.Applications;

public sealed class ApplicationWorkflowPageTests : IDisposable
{
    private const string AnimalId = "baf598c3-705b-4019-b5cd-aee6b051a283";
    private const string AccessCode = "test-only-staff-access-code";
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("pet-adoption-workflow-");

    [Fact]
    public async Task ApplicantCanViewAndWithdrawOwnApplication()
    {
        await using var factory = CreateFactory();
        using var owner = CreateClient(factory);
        using var receipt = await Submit(owner, "/Applications/Submit", new()
        {
            ["Input.AnimalId"] = AnimalId,
            ["Input.ContactEmail"] = "owner@example.test",
            ["Input.Reason"] = "I can provide a safe home."
        });
        Assert.Equal(HttpStatusCode.Redirect, receipt.StatusCode);
        var application = Assert.Single(factory.Services.GetRequiredService<IApplicationStore>().Applications);
        var statusPath = $"/Applications/Status/{application.Id}";

        using var stranger = CreateClient(factory);
        using var forbidden = await stranger.GetAsync(statusPath);
        Assert.Equal(HttpStatusCode.NotFound, forbidden.StatusCode);

        using var initial = await owner.GetAsync(statusPath);
        initial.EnsureSuccessStatusCode();
        var initialHtml = await initial.Content.ReadAsStringAsync();
        Assert.Contains("Submitted", initialHtml);
        using var staffAction = await Post(owner, statusPath, [], ReadToken(initialHtml), "StartReview");
        Assert.Equal(HttpStatusCode.NotFound, staffAction.StatusCode);

        using var withdrawal = await Submit(owner, statusPath, [], "Withdraw");
        Assert.Equal(HttpStatusCode.Redirect, withdrawal.StatusCode);
        using var current = await owner.GetAsync(statusPath);
        Assert.Contains("Withdrawn", await current.Content.ReadAsStringAsync());
        using var invalid = await Post(owner, statusPath, [], ReadToken(initialHtml), "Withdraw");
        Assert.Equal(HttpStatusCode.Conflict, invalid.StatusCode);
        Assert.Equal("Withdrawn", Assert.Single(factory.Services.GetRequiredService<IApplicationStore>().Applications).Status);
    }

    [Theory]
    [InlineData("Approve", "Approved")]
    [InlineData("Reject", "Rejected")]
    public async Task StaffCanReviewAndApplyDecisionOnlyFromUnderReview(string handler, string expected)
    {
        await using var factory = CreateFactory();
        using var staff = CreateClient(factory);
        using var locked = await staff.GetAsync("/Applications/Review");
        Assert.Equal(HttpStatusCode.Redirect, locked.StatusCode);
        using var deniedSignIn = await Submit(staff, "/Applications/StaffSignIn", new() { ["AccessCode"] = "wrong" });
        Assert.Equal(HttpStatusCode.OK, deniedSignIn.StatusCode);
        using var stillLocked = await staff.GetAsync("/Applications/Review");
        Assert.Equal(HttpStatusCode.Redirect, stillLocked.StatusCode);

        using var signIn = await Submit(staff, "/Applications/StaffSignIn", new() { ["AccessCode"] = AccessCode });
        Assert.Equal(HttpStatusCode.Redirect, signIn.StatusCode);

        var store = factory.Services.GetRequiredService<IApplicationStore>();
        var application = new AdoptionApplication(
            Guid.NewGuid(), Guid.Parse(AnimalId), "applicant@example.test", "Adoption reason.", DateTimeOffset.UtcNow);
        Assert.True(store.TryAdd(application));
        var statusPath = $"/Applications/Status/{application.Id}";
        using var queue = await staff.GetAsync("/Applications/Review");
        queue.EnsureSuccessStatusCode();
        Assert.Contains("Submitted", await queue.Content.ReadAsStringAsync());

        using var skippedReview = await Submit(staff, statusPath, new() { ["DecisionReason"] = "Reviewed details." }, handler);
        Assert.Equal(HttpStatusCode.Conflict, skippedReview.StatusCode);
        Assert.Equal("Submitted", Assert.Single(store.Applications).Status);

        using var started = await Submit(staff, statusPath, [], "StartReview");
        Assert.Equal(HttpStatusCode.Redirect, started.StatusCode);
        using var reviewing = await staff.GetAsync(statusPath);
        Assert.Contains("Under Review", await reviewing.Content.ReadAsStringAsync());
        using var staffWithdrawal = await Submit(staff, statusPath, [], "Withdraw");
        Assert.Equal(HttpStatusCode.NotFound, staffWithdrawal.StatusCode);
        using var missingReason = await Submit(staff, statusPath, [], handler);
        Assert.Equal(HttpStatusCode.BadRequest, missingReason.StatusCode);
        Assert.Equal("Under Review", Assert.Single(store.Applications).Status);

        using var decided = await Submit(staff, statusPath, new() { ["DecisionReason"] = "Reviewed details." }, handler);
        Assert.Equal(HttpStatusCode.Redirect, decided.StatusCode);
        using var current = await staff.GetAsync(statusPath);
        Assert.Contains(expected, await current.Content.ReadAsStringAsync());
        Assert.Equal(expected, Assert.Single(store.Applications).Status);

        await using var restartedFactory = CreateFactory();
        Assert.Equal(expected, restartedFactory.Services.GetRequiredService<IApplicationStore>().Get(application.Id)?.Status);
    }

    [Fact]
    public void StateDiagram_AllowsOnlyTheFiveDocumentedTransitions()
    {
        string[] statuses = ["Submitted", "Under Review", "Approved", "Rejected", "Withdrawn"];
        var allowed = new HashSet<(string Current, string Target)>
        {
            ("Submitted", "Under Review"),
            ("Submitted", "Withdrawn"),
            ("Under Review", "Approved"),
            ("Under Review", "Rejected"),
            ("Under Review", "Withdrawn")
        };

        foreach (var current in statuses)
        foreach (var target in statuses)
        {
            Assert.Equal(allowed.Contains((current, target)), ApplicationStatus.CanTransition(current, target));
        }
    }

    private WebApplicationFactory<Program> CreateFactory() => new WorkflowFactory(Path.Combine(directory.FullName, "applications.db"));

    private static HttpClient CreateClient(WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new() { AllowAutoRedirect = false });

    private static async Task<HttpResponseMessage> Submit(
        HttpClient client, string path, Dictionary<string, string> fields, string? handler = null)
    {
        using var page = await client.GetAsync(path);
        page.EnsureSuccessStatusCode();
        return await Post(client, path, fields, ReadToken(await page.Content.ReadAsStringAsync()), handler);
    }

    private static string ReadToken(string html)
    {
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(token.Success, "The form should include an antiforgery token.");
        return token.Groups[1].Value;
    }

    private static async Task<HttpResponseMessage> Post(
        HttpClient client, string path, Dictionary<string, string> fields, string token, string? handler)
    {
        fields["__RequestVerificationToken"] = token;
        using var form = new FormUrlEncodedContent(fields);
        return await client.PostAsync(handler is null ? path : $"{path}?handler={handler}", form);
    }

    public void Dispose()
    {
        File.Delete(Path.Combine(directory.FullName, "applications.db"));
        directory.Delete();
    }

    private sealed class WorkflowFactory(string databasePath) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ApplicationStorage:Path", databasePath);
            // PET-62: keep the store empty; fake seed data is tested in Seed/FakeDataSeederTests.
            builder.UseSetting("SeedData:Enabled", "false");
            builder.UseSetting("ApplicationReview:AccessCode", AccessCode);
            builder.ConfigureTestServices(services => services.AddDataProtection().UseEphemeralDataProtectionProvider());
        }
    }
}
