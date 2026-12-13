using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Core.Applications;

namespace PetAdoption.Tests.Applications;

public class SubmitPageTests : IDisposable
{
    private readonly DirectoryInfo databaseDirectory = Directory.CreateTempSubdirectory("pet-adoption-tests-");

    private string DatabasePath => Path.Combine(databaseDirectory.FullName, "applications.db");

    private const string PagePath = "/Applications/Submit";
    private const string AvailableAnimalId = "baf598c3-705b-4019-b5cd-aee6b051a283";
    private const string OtherAvailableAnimalId = "df11638d-c993-4c87-baae-3ed249df6d06";
    private const string OnHoldAnimalId = "aa79d809-bdec-464a-b777-eeccf08b9ee4";
    private const string ApplicantEmail = "ada@example.test";
    private const string Reason = "My household is ready to care for Miso.";
    private const string DuplicateMessage = "You already have an active application for this animal.";

    [Fact]
    public async Task ValidSubmission_StoresApplicationAndShowsReceiptWithoutResubmission()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        using var response = await SubmitAsync(client, AvailableAnimalId, ApplicantEmail, Reason);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = Assert.IsType<Uri>(response.Headers.Location);
        Assert.StartsWith("/Applications/Confirmation/", location.OriginalString);

        using var receipt = await client.GetAsync(location);
        var html = await receipt.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, receipt.StatusCode);
        Assert.Contains("<h1>Application confirmation</h1>", html);
        Assert.Contains("Your application was submitted.", html);
        Assert.Contains(">Submitted</span>", html);
        Assert.DoesNotContain("Submit application</button>", html);
        var reference = Regex.Match(html, @"Reference number <strong>([\da-f-]+)</strong>");
        Assert.True(reference.Success);

        using var refresh = await client.GetAsync(location);
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        Assert.Contains(reference.Groups[1].Value, await refresh.Content.ReadAsStringAsync());

        using var otherBrowser = factory.CreateClient(new() { AllowAutoRedirect = false });
        using var unownedReceipt = await otherBrowser.GetAsync(location);
        Assert.Equal(HttpStatusCode.NotFound, unownedReceipt.StatusCode);

        var store = factory.Services.GetRequiredService<IApplicationStore>();
        var application = Assert.Single(store.Applications);
        Assert.Equal(Guid.Parse(reference.Groups[1].Value), application.Id);
        Assert.Equal(Guid.Parse(AvailableAnimalId), application.AnimalId);
        Assert.Equal(ApplicantEmail, application.ContactEmail);
        Assert.Equal(Reason, application.Reason);
        Assert.Equal("Submitted", application.Status);
        Assert.Contains($"/Applications/Status/{application.Id}", html);
    }

    [Fact]
    public async Task ValidSubmission_PersistsApplicationAfterHostStops()
    {
        Guid reference;
        await using (var factory = CreateFactory())
        {
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            using var response = await SubmitAsync(client, AvailableAnimalId, ApplicantEmail, Reason);
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

            using var receipt = await client.GetAsync(response.Headers.Location);
            var html = await receipt.Content.ReadAsStringAsync();
            var match = Regex.Match(html, @"Reference number <strong>([a-f0-9-]+)</strong>");
            Assert.True(match.Success, "The receipt must show an application reference.");
            reference = Guid.Parse(match.Groups[1].Value);
        }

        await using var restartedFactory = CreateFactory();
        var store = restartedFactory.Services.GetRequiredService<IApplicationStore>();
        var application = Assert.Single(store.Applications);
        Assert.Equal(reference, application.Id);
        Assert.Equal(Guid.Parse(AvailableAnimalId), application.AnimalId);
        Assert.Equal(ApplicantEmail, application.ContactEmail);
        Assert.Equal(Reason, application.Reason);
        Assert.NotEqual(default, application.SubmittedAt);
        Assert.Equal("Submitted", application.Status);
    }

    [Theory]
    [InlineData("Submitted", ApplicantEmail)]
    [InlineData("Under Review", "  ADA@EXAMPLE.TEST  ")]
    public async Task DuplicateActiveApplication_ShowsExplanationAndKeepsOriginal(string status, string email)
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient(new() { AllowAutoRedirect = false });
        var store = factory.Services.GetRequiredService<IApplicationStore>();
        var original = SeedApplication(store, status);

        using var response = await SubmitAsync(client, AvailableAnimalId, email, "A different reason.");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(DuplicateMessage, html);
        Assert.Contains("A different reason.", html);
        Assert.DoesNotContain("Your application was submitted.", html);
        Assert.Contains("Submit application</button>", html);
        Assert.Equal(original, Assert.Single(store.Applications));
    }

    [Theory]
    [InlineData("Approved", AvailableAnimalId, ApplicantEmail)]
    [InlineData("Rejected", AvailableAnimalId, ApplicantEmail)]
    [InlineData("Withdrawn", AvailableAnimalId, ApplicantEmail)]
    [InlineData("Submitted", OtherAvailableAnimalId, ApplicantEmail)]
    [InlineData("Submitted", AvailableAnimalId, "other@example.test")]
    public async Task DistinctOrInactiveApplication_AllowsSubmission(string status, string animalId, string email)
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient(new() { AllowAutoRedirect = false });
        var store = factory.Services.GetRequiredService<IApplicationStore>();
        var original = SeedApplication(store, status);

        using var response = await SubmitAsync(client, animalId, email, "A new application.");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var applications = store.Applications;
        Assert.Contains(original, applications);
        var newApplication = Assert.Single(applications, application => application.Id != original.Id);
        Assert.Equal(Guid.Parse(animalId), newApplication.AnimalId);
        Assert.Equal(email, newApplication.ContactEmail);
        Assert.Equal("Submitted", newApplication.Status);
    }

    [Fact]
    public async Task ConcurrentDuplicateSubmissions_StoreOnlyOneApplication()
    {
        await using var firstFactory = CreateFactory();
        await using var secondFactory = CreateFactory();
        using var firstClient = firstFactory.CreateClient(new() { AllowAutoRedirect = false });
        using var secondClient = secondFactory.CreateClient(new() { AllowAutoRedirect = false });

        var submissions = await Task.WhenAll(
            SubmitAsync(firstClient, AvailableAnimalId, ApplicantEmail, Reason),
            SubmitAsync(secondClient, AvailableAnimalId, ApplicantEmail, "A different reason."));
        using var firstResponse = submissions[0];
        using var secondResponse = submissions[1];

        Assert.Single(submissions, response => response.StatusCode == HttpStatusCode.Redirect);
        var rejected = Assert.Single(submissions, response => response.StatusCode == HttpStatusCode.OK);
        Assert.Contains(DuplicateMessage, await rejected.Content.ReadAsStringAsync());
        var store = firstFactory.Services.GetRequiredService<IApplicationStore>();
        var saved = Assert.Single(store.Applications);
        Assert.Equal(firstResponse.StatusCode == HttpStatusCode.Redirect ? Reason : "A different reason.", saved.Reason);
    }

    [Theory]
    [InlineData("", "", "", "Select an animal.", "Enter your email address.", "Enter a reason for adopting.")]
    [InlineData(AvailableAnimalId, "invalid", "   ", "Enter a valid email address.", "Enter a reason for adopting.", null)]
    [InlineData(OnHoldAnimalId, ApplicantEmail, Reason, "Select an animal currently available for adoption.", Reason, null)]
    [InlineData("invalid", ApplicantEmail, Reason, "Select an animal currently available for adoption.", ApplicantEmail, null)]
    public async Task InvalidSubmission_ShowsFieldErrorsAndStoresNothing(
        string animalId, string email, string reason, string firstMessage,
        string secondMessage, string? thirdMessage)
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var response = await SubmitAsync(client, animalId, email, reason);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(firstMessage, html);
        Assert.Contains(secondMessage, html);
        if (thirdMessage is not null)
        {
            Assert.Contains(thirdMessage, html);
        }

        var store = factory.Services.GetRequiredService<IApplicationStore>();
        Assert.Empty(store.Applications);
    }

    private static AdoptionApplication SeedApplication(IApplicationStore store, string status)
    {
        var application = new AdoptionApplication(
            Guid.NewGuid(), Guid.Parse(AvailableAnimalId), ApplicantEmail, Reason, DateTimeOffset.UtcNow)
        {
            Status = status
        };
        Assert.True(store.TryAdd(application));
        return application;
    }

    private ApplicationFactory CreateFactory() => new(DatabasePath);

    private sealed class ApplicationFactory(string databasePath) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ApplicationStorage:Path", databasePath);
            // PET-62: keep the store empty; fake seed data is tested in Seed/FakeDataSeederTests.
            builder.UseSetting("SeedData:Enabled", "false");
            builder.ConfigureTestServices(services =>
                services.AddDataProtection().UseEphemeralDataProtectionProvider());
        }
    }

    public void Dispose()
    {
        File.Delete(DatabasePath);
        databaseDirectory.Delete();
    }

    private static async Task<HttpResponseMessage> SubmitAsync(
        HttpClient client, string animalId, string email, string reason)
    {
        using var page = await client.GetAsync(PagePath);
        page.EnsureSuccessStatusCode();
        var html = await page.Content.ReadAsStringAsync();
        var token = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(token.Success, "Anti-forgery token missing from the application form.");

        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Input.AnimalId"] = animalId,
            ["Input.ContactEmail"] = email,
            ["Input.Reason"] = reason,
            ["__RequestVerificationToken"] = token.Groups[1].Value
        });

        return await client.PostAsync(PagePath, content);
    }
}
