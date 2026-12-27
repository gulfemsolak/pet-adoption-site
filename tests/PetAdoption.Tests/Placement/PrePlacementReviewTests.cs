using PetAdoption.Core.Authorization;
using PetAdoption.Core.Decisions;
using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Placement;

/// <summary>PET-21: pre-placement review rules (PLC-SR-04, PLC-SR-05; cases CR-02-T01 to T05).</summary>
public class PrePlacementReviewTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

    private readonly InMemoryApplicationDecisionStore decisions = new();
    private readonly InMemoryPrePlacementReviewStore reviews = new();
    private readonly InMemoryPlacementRepository placements = new();
    private readonly Guid animalId = Guid.NewGuid();
    private readonly Guid applicationId = Guid.NewGuid();

    // CR-02-T01
    [Theory]
    [InlineData(Role.Staff, PrePlacementReviewOutcome.Cleared)]
    [InlineData(Role.Staff, PrePlacementReviewOutcome.NotCleared)]
    [InlineData(Role.Admin, PrePlacementReviewOutcome.Cleared)]
    public void Record_ByStaffOrAdmin_StoresOutcomeAndReasonTogether(Role role, PrePlacementReviewOutcome outcome)
    {
        CreateReviewService().Record(applicationId, role, outcome, "  Home visit completed  ");

        Assert.Equal(
            new PrePlacementReviewRecord(applicationId, outcome, role, "Home visit completed", Now),
            reviews.GetLatest(applicationId));
    }

    // CR-02-T02
    [Theory]
    [InlineData(null, "Valid reason")]
    [InlineData((PrePlacementReviewOutcome)999, "Valid reason")]
    [InlineData(PrePlacementReviewOutcome.NotCleared, null)]
    [InlineData(PrePlacementReviewOutcome.NotCleared, "")]
    [InlineData(PrePlacementReviewOutcome.NotCleared, "   ")]
    public void Record_WithoutOutcomeOrReason_IsRejectedAndKeepsExistingReview(
        PrePlacementReviewOutcome? outcome, string? reason)
    {
        var existing = SaveReview(applicationId, PrePlacementReviewOutcome.Cleared);

        Assert.Throws<ArgumentException>(() =>
            CreateReviewService().Record(applicationId, Role.Staff, outcome, reason));

        Assert.Equal(existing, reviews.GetLatest(applicationId));
    }

    // CR-02-T03
    [Theory]
    [InlineData(Role.Applicant)]
    [InlineData((Role)999)]
    public void Record_ByUnauthorizedRole_IsDeniedAndKeepsExistingReview(Role role)
    {
        var existing = SaveReview(applicationId, PrePlacementReviewOutcome.NotCleared);

        Assert.Throws<UnauthorizedAccessException>(() =>
            CreateReviewService().Record(
                applicationId, role, PrePlacementReviewOutcome.Cleared, "Self-clearance attempt"));

        Assert.Equal(existing, reviews.GetLatest(applicationId));
    }

    // CR-02-T04
    [Fact]
    public async Task Finalize_WithoutReview_IsBlockedAndAnimalStaysFree()
    {
        Approve(applicationId);

        await AssertBlockedAsync(applicationId, PlacementBlockReason.ReviewMissing);
        await AssertAnimalCanStillBePlacedAsync();
    }

    // CR-02-T04
    [Fact]
    public async Task Finalize_WhenReviewIsNotCleared_IsBlockedAndAnimalStaysFree()
    {
        Approve(applicationId);
        SaveReview(applicationId, PrePlacementReviewOutcome.NotCleared);

        await AssertBlockedAsync(applicationId, PlacementBlockReason.ReviewNotCleared);
        await AssertAnimalCanStillBePlacedAsync();
    }

    // CR-02-T04: a stored review without a reason is incomplete.
    [Fact]
    public async Task Finalize_WhenClearedReviewHasNoReason_IsBlocked()
    {
        Approve(applicationId);
        SaveReview(applicationId, PrePlacementReviewOutcome.Cleared, reason: " ");

        await AssertBlockedAsync(applicationId, PlacementBlockReason.ReviewMissing);
    }

    // CR-02-T05
    [Fact]
    public async Task Finalize_WithClearedReview_StillRequiresApprovalAndAFreeAnimal()
    {
        SaveReview(applicationId, PrePlacementReviewOutcome.Cleared);
        await AssertBlockedAsync(applicationId, PlacementBlockReason.ApplicationNotApproved);

        Approve(applicationId);
        var placement = await CreatePlacementService().FinalizeAsync(animalId, applicationId, Now);
        Assert.Equal(PlacementStatus.Confirmed, placement.Status);

        var secondApplication = Guid.NewGuid();
        Approve(secondApplication);
        SaveReview(secondApplication, PrePlacementReviewOutcome.Cleared);
        await Assert.ThrowsAsync<DuplicateConfirmedPlacementException>(() =>
            CreatePlacementService().FinalizeAsync(animalId, secondApplication, Now));
    }

    private PrePlacementReviewService CreateReviewService() =>
        new(new AuthorizationService(), reviews, new FixedTimeProvider());

    private PlacementFinalizationService CreatePlacementService() =>
        new(new ApprovedApplicationEligibilityPolicy(decisions, reviews), placements);

    private void Approve(Guid id) =>
        decisions.Save(new DecisionRecord(
            id.ToString(), DecisionOutcome.Approved, Role.Staff, "Suitable home", Now));

    private PrePlacementReviewRecord SaveReview(
        Guid id, PrePlacementReviewOutcome outcome, string reason = "Final check done")
    {
        var review = new PrePlacementReviewRecord(id, outcome, Role.Staff, reason, Now);
        reviews.Save(review);
        return review;
    }

    private async Task AssertBlockedAsync(Guid id, PlacementBlockReason expected)
    {
        var exception = await Assert.ThrowsAsync<IneligiblePlacementApplicationException>(() =>
            CreatePlacementService().FinalizeAsync(animalId, id, Now));
        Assert.Equal(expected, exception.Reason);
    }

    // No confirmed placement was stored if another eligible application can still take the animal.
    private async Task AssertAnimalCanStillBePlacedAsync()
    {
        var eligible = Guid.NewGuid();
        Approve(eligible);
        SaveReview(eligible, PrePlacementReviewOutcome.Cleared);

        var placement = await CreatePlacementService().FinalizeAsync(animalId, eligible, Now);

        Assert.Equal(eligible, placement.ApplicationId);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
