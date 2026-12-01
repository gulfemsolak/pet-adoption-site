using PetAdoption.Core.Placement;

namespace PetAdoption.Api.Placement;

public sealed class UnconfiguredPlacementEligibilityPolicy
    : IPlacementEligibilityPolicy
{
    public Task<bool> IsEligibleAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default)
    {
        throw new PlacementEligibilityUnavailableException();
    }
}
