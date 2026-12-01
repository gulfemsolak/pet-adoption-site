namespace PetAdoption.Core.Placement;

public sealed class DuplicateConfirmedPlacementException(Guid animalId)
    : InvalidOperationException(
        $"Animal {animalId} already has a confirmed placement.")
{
    public Guid AnimalId { get; } = animalId;
}
