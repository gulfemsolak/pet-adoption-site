namespace PetAdoption.Core.Animals;

public sealed class InvalidAnimalStatusTransitionException(
    AnimalStatus currentStatus,
    AnimalStatus requestedStatus)
    : InvalidOperationException(
        $"An animal cannot transition from {currentStatus} to {requestedStatus}.")
{
    public AnimalStatus CurrentStatus { get; } = currentStatus;

    public AnimalStatus RequestedStatus { get; } = requestedStatus;
}
