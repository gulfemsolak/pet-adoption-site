namespace PetAdoption.Core.Placement;

public sealed class PlacementRecord
{
    private PlacementRecord(Guid animalId, Guid applicationId)
    {
        AnimalId = animalId;
        ApplicationId = applicationId;
        Status = PlacementStatus.Pending;
    }

    public Guid AnimalId { get; }

    public Guid ApplicationId { get; }

    public PlacementStatus Status { get; private set; }

    public DateTimeOffset? ConfirmedAt { get; private set; }

    public static PlacementRecord CreatePending(
        Guid animalId,
        Guid applicationId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(animalId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(applicationId, Guid.Empty);

        return new PlacementRecord(animalId, applicationId);
    }

    public void Confirm(DateTimeOffset confirmedAt)
    {
        EnsureTransitionTo(PlacementStatus.Confirmed);

        Status = PlacementStatus.Confirmed;
        ConfirmedAt = confirmedAt;
    }

    public void Cancel()
    {
        EnsureTransitionTo(PlacementStatus.Cancelled);

        Status = PlacementStatus.Cancelled;
    }

    private void EnsureTransitionTo(PlacementStatus requestedStatus)
    {
        if (Status != PlacementStatus.Pending)
        {
            throw new InvalidPlacementTransitionException(
                Status,
                requestedStatus);
        }
    }
}
