namespace PetAdoption.Core.Animals;

/// <summary>
/// The only path to the Adopted status. Placement finalization calls this
/// after a placement is confirmed; staff cannot set Adopted directly.
/// </summary>
public interface IAnimalAdoptionRecorder
{
    Task MarkAdoptedAsync(
        Guid animalId,
        CancellationToken cancellationToken = default);
}
