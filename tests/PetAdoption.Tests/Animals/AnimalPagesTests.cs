using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Animals;
using PetAdoption.Core.Animals;

namespace PetAdoption.Tests.Animals;

public class AnimalPagesTests
{
    private const string AccessCode = "test-only-staff-access-code";

    [Fact]
    public async Task List_ShowsNameSpeciesAndStatusBadgeOfEachAnimal()
    {
        await using var factory = new AnimalPagesFactory();
        var service = factory.Services.GetRequiredService<AnimalService>();
        await service.CreateAsync("Test Cat Mia", "Cat", 2);
        var held = await service.CreateAsync("Test Dog Zeytin", "Dog", 4);
        await service.ChangeStatusAsync(held.Id, AnimalStatus.OnHold);
        using var client = CreateClient(factory);

        using var response = await client.GetAsync("/Animals");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Test Cat Mia", html);
        Assert.Contains("Cat", html);
        Assert.Contains("Test Dog Zeytin", html);
        Assert.Matches("class=\"status-badge[^\"]*\">Available<", html);
        Assert.Matches("class=\"status-badge[^\"]*\">On Hold<", html);
        Assert.DoesNotContain("No animals yet.", html);
    }

    [Fact]
    public async Task List_WhenStoreIsEmpty_ShowsEmptyState()
    {
        await using var factory = new AnimalPagesFactory();
        using var client = CreateClient(factory);

        using var response = await client.GetAsync("/Animals");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("No animals yet.", html);
    }

    [Fact]
    public async Task Details_ShowsPublicFieldsAndStatusBadge()
    {
        await using var factory = new AnimalPagesFactory();
        var service = factory.Services.GetRequiredService<AnimalService>();
        var animal = await service.CreateAsync(
            "Test Cat Mia",
            "Cat",
            2,
            "Fake calm indoor cat");
        using var client = CreateClient(factory);

        using var response = await client.GetAsync($"/Animals/Details/{animal.Id}");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Test Cat Mia", html);
        Assert.Contains("Fake calm indoor cat", html);
        Assert.Matches("class=\"status-badge[^\"]*\">Available<", html);
    }

    [Fact]
    public async Task Details_WhenIdIsUnknown_ReturnsFriendlyNotFoundPage()
    {
        await using var factory = new AnimalPagesFactory();
        using var client = CreateClient(factory);

        using var response = await client.GetAsync($"/Animals/Details/{Guid.NewGuid()}");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Animal not found", html);
        Assert.Contains("class=\"site-header\"", html);
    }

    [Fact]
    public async Task Create_WithoutSignIn_RedirectsToStaffSignIn()
    {
        await using var factory = new AnimalPagesFactory();
        using var client = CreateClient(factory);

        using var response = await client.GetAsync("/Animals/Create");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains(
            "/Applications/StaffSignIn",
            response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Create_WhenStaffPostsEmptyName_ShowsErrorAndStoresNothing()
    {
        await using var factory = new AnimalPagesFactory();
        using var client = CreateClient(factory);
        await SignInAsStaffAsync(client);

        using var response = await SubmitFormAsync(client, "/Animals/Create", new()
        {
            ["Input.Name"] = "",
            ["Input.Species"] = "Cat",
            ["Input.AgeInYears"] = "2",
            ["Input.Description"] = "Fake cat"
        });
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Name is required.", html);
        var service = factory.Services.GetRequiredService<AnimalService>();
        Assert.Empty(await service.ListAsync());
    }

    [Fact]
    public async Task Create_WhenStaffPostsValidData_RedirectsToDetails()
    {
        await using var factory = new AnimalPagesFactory();
        using var client = CreateClient(factory);
        await SignInAsStaffAsync(client);

        using var response = await SubmitFormAsync(client, "/Animals/Create", new()
        {
            ["Input.Name"] = "Test Cat Mia",
            ["Input.Species"] = "Cat",
            ["Input.AgeInYears"] = "2",
            ["Input.Description"] = "Fake calm indoor cat"
        });

        var service = factory.Services.GetRequiredService<AnimalService>();
        var stored = Assert.Single(await service.ListAsync());
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(
            $"/Animals/Details/{stored.Id}",
            response.Headers.Location?.OriginalString);
        Assert.Equal("Test Cat Mia", stored.Name);
        Assert.Equal(AnimalStatus.Available, stored.Status);
    }

    [Fact]
    public async Task Edit_WhenStaffPostsValidData_UpdatesAnimalAndKeepsStatus()
    {
        await using var factory = new AnimalPagesFactory();
        var service = factory.Services.GetRequiredService<AnimalService>();
        var animal = await service.CreateAsync("Test Dog Zeytin", "Dog", 4);
        await service.ChangeStatusAsync(animal.Id, AnimalStatus.OnHold);
        using var client = CreateClient(factory);
        await SignInAsStaffAsync(client);

        using var response = await SubmitFormAsync(client, $"/Animals/Edit/{animal.Id}", new()
        {
            ["Input.Name"] = "Test Dog Zeytin Jr",
            ["Input.Species"] = "Dog",
            ["Input.AgeInYears"] = "5",
            ["Input.Description"] = "Fake updated dog"
        });

        var stored = await service.GetAsync(animal.Id);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(
            $"/Animals/Details/{animal.Id}",
            response.Headers.Location?.OriginalString);
        Assert.Equal("Test Dog Zeytin Jr", stored.Name);
        Assert.Equal(5, stored.AgeInYears);
        Assert.Equal(AnimalStatus.OnHold, stored.Status);
    }

    [Fact]
    public async Task Root_RedirectsToAnimalList()
    {
        await using var factory = new AnimalPagesFactory();
        using var client = CreateClient(factory);

        using var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Animals", response.Headers.Location?.OriginalString);
    }

    private static HttpClient CreateClient(WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    private static async Task SignInAsStaffAsync(HttpClient client)
    {
        using var response = await SubmitFormAsync(client, "/Applications/StaffSignIn", new()
        {
            ["AccessCode"] = AccessCode
        });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static async Task<HttpResponseMessage> SubmitFormAsync(
        HttpClient client,
        string path,
        Dictionary<string, string> fields)
    {
        using var page = await client.GetAsync(path);
        page.EnsureSuccessStatusCode();
        fields["__RequestVerificationToken"] =
            ExtractAntiForgeryToken(await page.Content.ReadAsStringAsync());

        using var form = new FormUrlEncodedContent(fields);
        return await client.PostAsync(path, form);
    }

    private static string ExtractAntiForgeryToken(string html)
    {
        var match = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"",
            RegexOptions.CultureInvariant);
        Assert.True(match.Success, "Anti-forgery token missing from the form.");
        return match.Groups[1].Value;
    }

    private sealed class AnimalPagesFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting(AnimalSeedData.SeedSettingKey, "false");
            builder.UseSetting("ApplicationReview:AccessCode", AccessCode);
            builder.ConfigureTestServices(services =>
                services.AddDataProtection().UseEphemeralDataProtectionProvider());
        }
    }
}
