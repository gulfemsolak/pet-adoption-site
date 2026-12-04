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
    private const string OnHoldAnimalId = "aa79d809-bdec-464a-b777-eeccf08b9ee4";
    private const string ApplicantEmail = "ada@example.test";
    private const string Reason = "My household is ready to care for Miso.";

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
        Assert.NotNull(response.Headers.Location);

        using var receipt = await client.GetAsync(response.Headers.Location);
        var html = await receipt.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, receipt.StatusCode);
        Assert.Contains("Your application was submitted.", html);
        var reference = Regex.Match(html, @"Reference number <strong>([\da-f-]+)</strong>");
        Assert.True(reference.Success);

        using var refresh = await client.GetAsync(response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);

        var store = factory.Services.GetRequiredService<IApplicationStore>();
        var application = Assert.Single(store.Applications);
        Assert.Equal(Guid.Parse(reference.Groups[1].Value), application.Id);
        Assert.Equal(Guid.Parse(AvailableAnimalId), application.AnimalId);
        Assert.Equal(ApplicantEmail, application.ContactEmail);
        Assert.Equal(Reason, application.Reason);
        Assert.Equal("Submitted", application.Status);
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

    private ApplicationFactory CreateFactory() => new(DatabasePath);

    private sealed class ApplicationFactory(string databasePath) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ApplicationStorage:Path", databasePath);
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
