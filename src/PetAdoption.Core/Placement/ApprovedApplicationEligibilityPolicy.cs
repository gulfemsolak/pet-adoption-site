using PetAdoption.Core.Decisions;

namespace PetAdoption.Core.Placement;

public sealed class ApprovedApplicationEligibilityPolicy(
    IApplicationDecisionStore decisionStore,
    IPrePlacementReviewStore reviewStore) : IPlacementEligibilityPolicy
{
    public async Task<bool> IsEligibleAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default) =>
        await GetBlockReasonAsync(applicationId, cancellationToken) is null;

    public Task<PlacementBlockReason?> GetBlockReasonAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var decision = decisionStore.GetLatest(applicationId.ToString());
        if (decision?.Outcome != DecisionOutcome.Approved)
        {
            return Task.FromResult<PlacementBlockReason?>(PlacementBlockReason.ApplicationNotApproved);
        }

        // A review without a reason is incomplete, so it counts as missing.
        var review = reviewStore.GetLatest(applicationId);
        PlacementBlockReason? blockReason = review switch
        {
            null => PlacementBlockReason.ReviewMissing,
            { Reason: var reason } when string.IsNullOrWhiteSpace(reason) => PlacementBlockReason.ReviewMissing,
            { Outcome: PrePlacementReviewOutcome.Cleared } => null,
            _ => PlacementBlockReason.ReviewNotCleared
        };
        return Task.FromResult(blockReason);
    }
}
