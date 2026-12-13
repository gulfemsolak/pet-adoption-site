using PetAdoption.Core.Animals;
using PetAdoption.Core.Applications;

namespace PetAdoption.Api.Seed;

/// <summary>
/// Loads obviously fake animals and adoption applications for local
/// development and the Docker test environment (PET-62 / OPS-08).
/// Seeding is idempotent: animals use fixed ids and are only added when
/// missing, and applications are only added when the application store is
/// empty, so a restart never creates duplicates. All names start with
/// "Test" and all emails end with @example.com.
/// </summary>
public sealed class FakeDataSeeder(
    IAnimalRepository animalRepository,
    AnimalService animalService,
    IApplicationStore applicationStore,
    ApplicationWorkflow applicationWorkflow,
    TimeProvider timeProvider)
{
    /// <summary>General switch for all fake data (default true).</summary>
    public const string EnabledSettingKey = "SeedData:Enabled";

    /// <summary>Original PET-4 switch; still turns all seeding off when false.</summary>
    public const string AnimalsSettingKey = "Animals:SeedFakeData";

    public static readonly IReadOnlyList<FakeAnimal> FakeAnimals =
    [
        new(Guid.Parse("5eed0000-0000-4000-8000-000000000001"), "Test Cat Mia", "Cat", 2, "Fake calm indoor cat.", AnimalStatus.Available),
        new(Guid.Parse("5eed0000-0000-4000-8000-000000000002"), "Test Dog Zeytin", "Dog", 4, "Fake friendly dog that loves walks.", AnimalStatus.Available),
        new(Guid.Parse("5eed0000-0000-4000-8000-000000000003"), "Test Rabbit Bulut", "Rabbit", 1, "Fake quiet rabbit.", AnimalStatus.Available),
        new(Guid.Parse("5eed0000-0000-4000-8000-000000000004"), "Test Dog Karabas", "Dog", 7, "Fake senior dog, on hold.", AnimalStatus.OnHold)
    ];

    public static readonly IReadOnlyList<FakeApplication> FakeApplications =
    [
        new(Guid.Parse("5eed0000-0000-4000-8000-0000000000a1"), FakeAnimals[0].Id, "ada@example.com",
            "Test Applicant Ada: fake application. Quiet flat, works from home.", ApplicationStatus.Submitted),
        new(Guid.Parse("5eed0000-0000-4000-8000-0000000000a2"), FakeAnimals[1].Id, "bora@example.com",
            "Test Applicant Bora: fake application. House with a garden.", ApplicationStatus.UnderReview),
        new(Guid.Parse("5eed0000-0000-4000-8000-0000000000a3"), FakeAnimals[2].Id, "cem@example.com",
            "Test Applicant Cem: fake application. Has kept rabbits before.", ApplicationStatus.Submitted)
    ];

    public static bool IsEnabled(IConfiguration configuration, IHostEnvironment environment) =>
        environment.IsDevelopment()
        && configuration.GetValue(EnabledSettingKey, defaultValue: true)
        && configuration.GetValue(AnimalsSettingKey, defaultValue: true);

    public async Task<FakeDataSeedResult> SeedAsync(CancellationToken cancellationToken = default)
    {
        var animalsAdded = await SeedAnimalsAsync(cancellationToken);
        var applicationsAdded = SeedApplications();
        return new FakeDataSeedResult(animalsAdded, applicationsAdded);
    }

    private async Task<int> SeedAnimalsAsync(CancellationToken cancellationToken)
    {
        var added = 0;
        foreach (var fake in FakeAnimals)
        {
            if (await animalRepository.GetAsync(fake.Id, cancellationToken) is not null)
            {
                continue;
            }

            await animalRepository.AddAsync(
                new Animal(fake.Id, fake.Name, fake.Species, fake.AgeInYears, fake.Description),
                cancellationToken);
            if (fake.Status != AnimalStatus.Available)
            {
                await animalService.ChangeStatusAsync(fake.Id, fake.Status, cancellationToken);
            }

            added++;
        }

        return added;
    }

    private int SeedApplications()
    {
        // Applications live in SQLite and survive restarts: only seed an empty store.
        if (applicationStore.Applications.Count > 0)
        {
            return 0;
        }

        var now = timeProvider.GetUtcNow();
        var added = 0;
        foreach (var (fake, index) in FakeApplications.Select((fake, index) => (fake, index)))
        {
            var application = new AdoptionApplication(
                fake.Id,
                fake.AnimalId,
                fake.ContactEmail,
                fake.Reason,
                now.AddDays(-(FakeApplications.Count - index)));
            if (!applicationStore.TryAdd(application))
            {
                continue;
            }

            if (fake.Status == ApplicationStatus.UnderReview)
            {
                applicationWorkflow.Transition(application, ApplicationStatus.UnderReview);
            }

            added++;
        }

        return added;
    }
}

public sealed record FakeAnimal(
    Guid Id,
    string Name,
    string Species,
    int AgeInYears,
    string Description,
    AnimalStatus Status);

public sealed record FakeApplication(
    Guid Id,
    Guid AnimalId,
    string ContactEmail,
    string Reason,
    string Status);

public sealed record FakeDataSeedResult(int AnimalsAdded, int ApplicationsAdded);

public static class FakeDataSeedingExtensions
{
    public static IServiceCollection AddFakeDataSeeder(this IServiceCollection services) =>
        services.AddSingleton<FakeDataSeeder>();

    /// <summary>
    /// Seeds fake data at startup in Development only, unless
    /// <c>SeedData:Enabled=false</c> or <c>Animals:SeedFakeData=false</c>.
    /// </summary>
    public static async Task SeedFakeDataInDevelopmentAsync(this WebApplication app)
    {
        if (!FakeDataSeeder.IsEnabled(app.Configuration, app.Environment))
        {
            return;
        }

        var result = await app.Services.GetRequiredService<FakeDataSeeder>().SeedAsync();
        app.Logger.LogInformation(
            "Fake seed data loaded: {AnimalsAdded} animals and {ApplicationsAdded} applications added.",
            result.AnimalsAdded,
            result.ApplicationsAdded);
    }
}
