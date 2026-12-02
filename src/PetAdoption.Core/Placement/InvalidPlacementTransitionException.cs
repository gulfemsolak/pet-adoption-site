namespace PetAdoption.Core.Placement;

public sealed class InvalidPlacementTransitionException(
    PlacementStatus currentStatus,
    PlacementStatus requestedStatus)
    : InvalidOperationException(
        $"A placement cannot transition from {currentStatus} to {requestedStatus}.")
{
    public PlacementStatus CurrentStatus { get; } = currentStatus;

    public PlacementStatus RequestedStatus { get; } = requestedStatus;
}
