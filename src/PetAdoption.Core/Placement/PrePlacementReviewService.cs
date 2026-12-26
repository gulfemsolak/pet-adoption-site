using PetAdoption.Core.Authorization;

namespace PetAdoption.Core.Placement;

public sealed class PrePlacementReviewService(
    AuthorizationService authorizationService,
    IPrePlacementReviewStore reviewStore,
    TimeProvider timeProvider)
{
    public PrePlacementReviewRecord Record(
        Guid applicationId,
        Role actorRole,
        PrePlacementReviewOutcome? outcome,
        string? reason)
    {
        throw new NotImplementedException();
    }
}
