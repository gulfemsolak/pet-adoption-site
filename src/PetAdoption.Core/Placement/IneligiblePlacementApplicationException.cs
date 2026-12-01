namespace PetAdoption.Core.Placement;

public sealed class IneligiblePlacementApplicationException(Guid applicationId)
    : InvalidOperationException(
        $"Application {applicationId} is not eligible for placement.")
{
    public Guid ApplicationId { get; } = applicationId;
}
