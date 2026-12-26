namespace PetAdoption.Core.Placement;

public interface IPrePlacementReviewStore
{
    /// <summary>Stores the review and replaces an earlier one for the same application.</summary>
    void Save(PrePlacementReviewRecord review);

    PrePlacementReviewRecord? GetLatest(Guid applicationId);
}
