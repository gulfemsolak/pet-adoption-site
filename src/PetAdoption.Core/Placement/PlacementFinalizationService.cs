namespace PetAdoption.Core.Placement;

public sealed class PlacementFinalizationService(
    IPlacementEligibilityPolicy eligibilityPolicy,
    IPlacementRepository placementRepository)
{
    public async Task<PlacementRecord> FinalizeAsync(
        Guid animalId,
        Guid applicationId,
        DateTimeOffset confirmedAt,
        CancellationToken cancellationToken = default)
    {
        var isEligible = await eligibilityPolicy.IsEligibleAsync(
            applicationId,
            cancellationToken);

        if (!isEligible)
        {
            throw new IneligiblePlacementApplicationException(applicationId);
        }

        var placement = PlacementRecord.CreatePending(
            animalId,
            applicationId);
        placement.Confirm(confirmedAt);

        var wasAdded = await placementRepository.TryAddConfirmedAsync(
            placement,
            cancellationToken);

        if (!wasAdded)
        {
            throw new DuplicateConfirmedPlacementException(animalId);
        }

        return placement;
    }
}
