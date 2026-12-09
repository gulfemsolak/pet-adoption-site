using PetAdoption.Core.Animals;

namespace PetAdoption.Api.Animals;

/// <summary>
/// Obviously fake animals for local development only. Never used in tests
/// (they set <c>Animals:SeedFakeData</c> to false) or outside Development.
/// </summary>
public static class AnimalSeedData
{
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
