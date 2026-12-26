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
        authorizationService.EnsureAuthorized(actorRole, ProtectedAction.StaffOperation);
        ArgumentOutOfRangeException.ThrowIfEqual(applicationId, Guid.Empty);

        if (outcome is not { } recordedOutcome || !Enum.IsDefined(recordedOutcome))
        {
            throw new ArgumentException("A review outcome is required.", nameof(outcome));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("A review reason is required.", nameof(reason));
        }

        var review = new PrePlacementReviewRecord(
            applicationId,
            recordedOutcome,
            actorRole,
            reason.Trim(),
            timeProvider.GetUtcNow());
        reviewStore.Save(review);
        return review;
    }
}
