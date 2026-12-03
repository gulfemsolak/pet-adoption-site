namespace PetAdoption.Core.Animals;

public sealed class AnimalNotFoundException(Guid animalId)
    : InvalidOperationException($"Animal {animalId} was not found.")
{
    public Guid AnimalId { get; } = animalId;
}
