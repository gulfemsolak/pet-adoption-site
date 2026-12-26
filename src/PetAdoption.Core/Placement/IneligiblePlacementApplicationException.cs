namespace PetAdoption.Core.Placement;

public sealed class IneligiblePlacementApplicationException(
    Guid applicationId,
    PlacementBlockReason reason = PlacementBlockReason.ApplicationNotApproved)
    : InvalidOperationException(
        $"Application {applicationId} is not eligible for placement.")
{
    public Guid ApplicationId { get; } = applicationId;

    public PlacementBlockReason Reason { get; } = reason;
}
