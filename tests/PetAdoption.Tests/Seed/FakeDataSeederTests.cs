using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Seed;
using PetAdoption.Core.Animals;
using PetAdoption.Core.Applications;

namespace PetAdoption.Tests.Seed;

/// <summary>
/// PET-62 / OPS-08: synthetic seed data is loaded once, never duplicated on
/// restart, can be switched off, and contains only obviously fake data.
/// </summary>
public sealed class FakeDataSeederTests : IDisposable
{
    private readonly DirectoryInfo directory =
        Directory.CreateTempSubdirectory("pet-adoption-seed-");

    private string DatabasePath => Path.Combine(directory.FullName, "applications.db");

    [Fact]
    public async Task Seed_EmptyStores_CreatesFakeAnimalsAndApplications()
    {
        var (repository, store, seeder) = CreateSeeder();

        var result = await seeder.SeedAsync();

        var animals = await repository.ListAsync();
        Assert.Equal(FakeDataSeeder.FakeAnimals.Count, animals.Count);
        Assert.Equal(FakeDataSeeder.FakeAnimals.Count, result.AnimalsAdded);
        Assert.All(animals, animal => Assert.StartsWith("Test ", animal.Name));
        Assert.Equal(FakeDataSeeder.FakeApplications.Count, store.Applications.Count);
        Assert.Equal(FakeDataSeeder.FakeApplications.Count, result.ApplicationsAdded);
        Assert.InRange(store.Applications.Count, 2, 3);
        Assert.Contains(store.Applications, application => application.ContactEmail == "ada@example.com");
        Assert.All(store.Applications, application => Assert.StartsWith("Test Applicant ", application.Reason));
    }

    [Fact]
    public async Task Seed_ApplicationsPointAtSeededAvailableAnimals()
    {
        var (repository, store, seeder) = CreateSeeder();

        await seeder.SeedAsync();

        foreach (var application in store.Applications)
        {
            var animal = await repository.GetAsync(application.AnimalId);
            Assert.NotNull(animal);
            Assert.Equal(AnimalStatus.Available, animal.Status);
        }
    }

    [Fact]
    public async Task Seed_Twice_DoesNotDuplicateAnimalsOrApplications()
    {
        var (repository, store, seeder) = CreateSeeder();

        await seeder.SeedAsync();
        var second = await seeder.SeedAsync();

        Assert.Equal(0, second.AnimalsAdded);
        Assert.Equal(0, second.ApplicationsAdded);
        Assert.Equal(FakeDataSeeder.FakeAnimals.Count, (await repository.ListAsync()).Count);
        Assert.Equal(FakeDataSeeder.FakeApplications.Count, store.Applications.Count);
    }

    [Fact]
    public async Task Seed_WhenStoreAlreadyHasApplications_LeavesApplicationsAlone()
    {
        var (_, store, seeder) = CreateSeeder();
        store.TryAdd(new AdoptionApplication(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "someone@example.com",
            "Existing fake application.",
            DateTimeOffset.UnixEpoch));

        var result = await seeder.SeedAsync();

        Assert.Equal(0, result.ApplicationsAdded);
        Assert.Single(store.Applications);
    }

    [Fact]
    public void FakeData_UsesOnlyExampleDotComEmails()
    {
        Assert.NotEmpty(FakeDataSeeder.FakeApplications);
        Assert.All(
            FakeDataSeeder.FakeApplications,
            application => Assert.EndsWith("@example.com", application.ContactEmail));
    }

    [Fact]
    public async Task Startup_InDevelopment_SeedsOnceAcrossRestarts()
    {
        await using (var first = CreateFactory())
        {
            using var client = first.CreateClient();
            var listed = await client.GetFromJsonAsync<JsonElement>("/api/animals");
            Assert.True(listed.GetArrayLength() > 0);
            Assert.Equal(
                FakeDataSeeder.FakeApplications.Count,
                first.Services.GetRequiredService<IApplicationStore>().Applications.Count);
        }

        await using var restarted = CreateFactory();
        restarted.CreateClient().Dispose();

        Assert.Equal(
            FakeDataSeeder.FakeApplications.Count,
            restarted.Services.GetRequiredService<IApplicationStore>().Applications.Count);
    }

    [Theory]
    [InlineData(FakeDataSeeder.EnabledSettingKey)]
    [InlineData(FakeDataSeeder.AnimalsSettingKey)]
    public async Task Startup_WithSeedingSwitchedOff_CreatesNothing(string settingKey)
    {
        await using var factory = CreateFactory((settingKey, "false"));
        using var client = factory.CreateClient();

        var listed = await client.GetFromJsonAsync<JsonElement>("/api/animals");

        Assert.Equal(0, listed.GetArrayLength());
        Assert.Empty(factory.Services.GetRequiredService<IApplicationStore>().Applications);
    }

    [Fact]
    public async Task Startup_OutsideDevelopment_DoesNotSeed()
    {
        await using var factory = CreateFactory().WithWebHostBuilder(
            builder => builder.UseEnvironment("Production"));
        using var client = factory.CreateClient();

        var listed = await client.GetFromJsonAsync<JsonElement>("/api/animals");

        Assert.Equal(0, listed.GetArrayLength());
        Assert.Empty(factory.Services.GetRequiredService<IApplicationStore>().Applications);
    }

    public void Dispose() => directory.Delete(recursive: true);

    private static (InMemoryAnimalRepository, InMemoryApplicationStore, FakeDataSeeder) CreateSeeder()
    {
        var repository = new InMemoryAnimalRepository();
        var store = new InMemoryApplicationStore();
        var seeder = new FakeDataSeeder(
            repository,
            new AnimalService(repository),
            store,
            new ApplicationWorkflow(store),
            TimeProvider.System);
        return (repository, store, seeder);
    }

    private WebApplicationFactory<Program> CreateFactory(params (string Key, string Value)[] settings) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("ApplicationStorage:Path", DatabasePath);
            foreach (var (key, value) in settings)
            {
                builder.UseSetting(key, value);
            }
        });

    private sealed class InMemoryApplicationStore : IApplicationStore
    {
        private readonly List<AdoptionApplication> applications = [];

        public IReadOnlyCollection<AdoptionApplication> Applications => applications.ToArray();

        public AdoptionApplication? Get(Guid id) => applications.SingleOrDefault(a => a.Id == id);

        public bool TryUpdateStatus(AdoptionApplication application, string target)
        {
            var index = applications.FindIndex(
                a => a.Id == application.Id && a.Status == application.Status);
            if (index < 0)
            {
                return false;
            }

            applications[index] = applications[index] with { Status = target };
            return true;
        }

        public bool TryAdd(AdoptionApplication application)
        {
            applications.Add(application);
            return true;
        }
    }
}
