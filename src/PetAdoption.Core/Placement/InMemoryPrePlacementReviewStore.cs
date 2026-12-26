using System.Collections.Concurrent;

namespace PetAdoption.Core.Placement;

public sealed class InMemoryPrePlacementReviewStore : IPrePlacementReviewStore
{
    private readonly ConcurrentDictionary<Guid, PrePlacementReviewRecord> reviewsByApplication = new();

    public void Save(PrePlacementReviewRecord review)
    {
        ArgumentNullException.ThrowIfNull(review);
        reviewsByApplication[review.ApplicationId] = review;
    }

    public PrePlacementReviewRecord? GetLatest(Guid applicationId) =>
        reviewsByApplication.GetValueOrDefault(applicationId);
}
