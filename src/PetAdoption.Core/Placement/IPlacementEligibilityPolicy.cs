namespace PetAdoption.Core.Placement;

public interface IPlacementEligibilityPolicy
{
    Task<bool> IsEligibleAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default);

    /// <summary>Returns why the placement is blocked, or null when it is allowed.</summary>
    async Task<PlacementBlockReason?> GetBlockReasonAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default) =>
        await IsEligibleAsync(applicationId, cancellationToken)
            ? null
            : PlacementBlockReason.ApplicationNotApproved;
}
