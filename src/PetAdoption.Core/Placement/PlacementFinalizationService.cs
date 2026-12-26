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
        var blockReason = await eligibilityPolicy.GetBlockReasonAsync(
            applicationId,
            cancellationToken);

        if (blockReason is { } reason)
        {
            throw new IneligiblePlacementApplicationException(applicationId, reason);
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
