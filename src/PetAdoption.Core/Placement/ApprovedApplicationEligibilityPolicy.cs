using PetAdoption.Core.Decisions;

namespace PetAdoption.Core.Placement;

public sealed class ApprovedApplicationEligibilityPolicy(
    IApplicationDecisionStore decisionStore,
    IPrePlacementReviewStore reviewStore) : IPlacementEligibilityPolicy
{
    public Task<bool> IsEligibleAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var decision = decisionStore.GetLatest(applicationId.ToString());
        return Task.FromResult(decision?.Outcome == DecisionOutcome.Approved);
    }
}
