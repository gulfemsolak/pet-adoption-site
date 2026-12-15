using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PetAdoption.Core;
using PetAdoption.Core.Animals;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Tests.Layout;

public sealed class StaffDashboardAndHistoryTests
{
    [Fact]
    public async Task Dashboard_ForSignedInStaff_DisplaysAnimalStatusCountsAndPendingApplications()
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication("TestStaff")
                    .AddScheme<AuthenticationSchemeOptions, TestStaffAuthHandler>("TestStaff", _ => { });
            });
        });

        var animalService = factory.Services.GetRequiredService<AnimalService>();
        var applicationStore = factory.Services.GetRequiredService<IApplicationStore>();

        var animal = await animalService.CreateAsync("Pamuk", "Cat", 2);
        var pendingApp = new AdoptionApplication(
            Guid.NewGuid(),
            animal.Id,
            "adopter@example.com",
            "Experienced cat owner",
            DateTimeOffset.UtcNow);
        Assert.True(applicationStore.TryAdd(pendingApp));

        using var client = factory.CreateClient();
        var response = await client.GetAsync("/Dashboard");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Animal Status Counts", html);
        Assert.Contains("Available", html);
        Assert.Contains("Pending Applications", html);
        Assert.Contains("adopter@example.com", html);
    }

    [Fact]
    public async Task Dashboard_WithoutStaffSignIn_RedirectsToStaffSignIn()
    {
        var directory = Directory.CreateTempSubdirectory("pet-adoption-dashboard-");
        try
        {
            await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ApplicationStorage:Path", Path.Combine(directory.FullName, "applications.db"));
                builder.UseSetting("SeedData:Enabled", "false");
            });
            var applicationStore = factory.Services.GetRequiredService<IApplicationStore>();
            Assert.True(applicationStore.TryAdd(new AdoptionApplication(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "adopter@example.com",
                "Experienced cat owner",
                DateTimeOffset.UtcNow)));

            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            using var response = await client.GetAsync("/Dashboard");
            var html = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("/Applications/StaffSignIn", response.Headers.Location?.OriginalString);
            Assert.DoesNotContain("adopter@example.com", html);
        }
        finally
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task History_ForAuthenticatedStaff_DisplaysUserDateTimeAndDecision()
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication("TestStaff")
                    .AddScheme<AuthenticationSchemeOptions, TestStaffAuthHandler>("TestStaff", _ => { });
            });
        });

        var applicationStore = factory.Services.GetRequiredService<IApplicationStore>();
        var historyService = factory.Services.GetRequiredService<ApplicationHistoryService>();

        var appId = Guid.NewGuid();
        Assert.True(applicationStore.TryAdd(new AdoptionApplication(
            appId,
            Guid.NewGuid(),
            "applicant@example.com",
            "Loving home",
            DateTimeOffset.UtcNow)));

        var timestamp = new DateTimeOffset(2026, 12, 14, 18, 30, 0, TimeSpan.Zero);
        historyService.RecordDecision(
            appId.ToString(),
            "staff.said",
            nameof(Role.Staff),
            "Approved",
            "Home check verified",
            timestamp);

        using var client = factory.CreateClient();
        var response = await client.GetAsync("/Applications/History");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("staff.said", html);
        Assert.Contains("2026-12-14 18:30", html);
        Assert.Contains("Approved", html);
    }

    private sealed class TestStaffAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "staff.said"),
                new Claim(ClaimTypes.Role, nameof(Role.Staff))
            };
            var identity = new ClaimsIdentity(claims, "TestStaff");
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, "TestStaff");
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
