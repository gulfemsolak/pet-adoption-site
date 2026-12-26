namespace PetAdoption.Core.Placement;

public sealed class IneligiblePlacementApplicationException(
    Guid applicationId,
    PlacementBlockReason reason = PlacementBlockReason.ApplicationNotApproved)
    : InvalidOperationException(reason switch
    {
        PlacementBlockReason.ReviewMissing =>
            $"Application {applicationId} needs a completed pre-placement review before placement.",
        PlacementBlockReason.ReviewNotCleared =>
            $"The pre-placement review of application {applicationId} is Not Cleared.",
        _ => $"Application {applicationId} is not eligible for placement."
    })
{
    public Guid ApplicationId { get; } = applicationId;

    public PlacementBlockReason Reason { get; } = reason;
}
