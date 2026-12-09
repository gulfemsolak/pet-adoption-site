using PetAdoption.Core.Animals;

namespace PetAdoption.Api.Animals;

/// <summary>
/// Obviously fake animals for local development only. Seeding runs only in
/// the Development environment and can be switched off with
/// <c>Animals:SeedFakeData=false</c> (the tests do this).
/// </summary>
public static class AnimalSeedData
{
    public const string SeedSettingKey = "Animals:SeedFakeData";

    public static async Task SeedFakeAnimalsInDevelopmentAsync(
        this WebApplication app)
    {
        if (!app.Environment.IsDevelopment()
            || !app.Configuration.GetValue(SeedSettingKey, defaultValue: true))
        {
            return;
        }

        await SeedAsync(app.Services.GetRequiredService<AnimalService>());
    }

    public static async Task SeedAsync(
        AnimalService service,
        CancellationToken cancellationToken = default)
    {
        await service.CreateAsync("Test Cat Mia", "Cat", 2, "Fake calm indoor cat.", cancellationToken);
        await service.CreateAsync("Test Dog Zeytin", "Dog", 4, "Fake friendly dog that loves walks.", cancellationToken);
        await service.CreateAsync("Test Rabbit Bulut", "Rabbit", 1, "Fake quiet rabbit.", cancellationToken);

        var onHold = await service.CreateAsync("Test Dog Karabas", "Dog", 7, "Fake senior dog, on hold.", cancellationToken);
        await service.ChangeStatusAsync(onHold.Id, AnimalStatus.OnHold, cancellationToken);
    }
}
