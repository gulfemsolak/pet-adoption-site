using PetAdoption.Api.Seed;

namespace PetAdoption.Api.Animals;

/// <summary>
/// Kept for backwards compatibility: fake animal seeding moved to
/// <see cref="FakeDataSeeder"/> (PET-62). Setting
/// <c>Animals:SeedFakeData=false</c> still switches all seeding off (the
/// tests do this).
/// </summary>
public static class AnimalSeedData
{
    public const string SeedSettingKey = FakeDataSeeder.AnimalsSettingKey;
}
