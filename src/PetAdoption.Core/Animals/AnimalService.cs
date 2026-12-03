namespace PetAdoption.Core.Animals;

public sealed class AnimalService(IAnimalRepository animalRepository)
{
    public Task<Animal> CreateAsync(
        string name,
        string species,
        int ageInYears,
        string? description = null,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<Animal> UpdateAsync(
        Guid id,
        string name,
        string species,
        int ageInYears,
        string? description = null,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
