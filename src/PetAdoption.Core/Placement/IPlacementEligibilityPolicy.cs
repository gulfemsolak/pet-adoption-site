namespace PetAdoption.Core.Placement;

public interface IPlacementEligibilityPolicy
{
    Task<bool> IsEligibleAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default);
}
