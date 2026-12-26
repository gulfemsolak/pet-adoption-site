using PetAdoption.Core.Authorization;
using PetAdoption.Core.Decisions;
using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Placement;

public class ApprovedApplicationEligibilityTests
{
    [Fact]
    public async Task IsEligible_WhenLatestDecisionIsApproved_ReturnsTrue()
    {
        var store = new InMemoryApplicationDecisionStore();
        var reviews = new InMemoryPrePlacementReviewStore();
        var decisions = new ApplicationDecisionService(
            new AuthorizationService(),
            store);
        var applicationId = Guid.NewGuid();
        decisions.Approve(applicationId.ToString(), Role.Staff, "Home visit passed");
        SaveClearedReview(reviews, applicationId);
        var policy = new ApprovedApplicationEligibilityPolicy(store, reviews);

        var eligible = await policy.IsEligibleAsync(applicationId);

        Assert.True(eligible);
    }

    [Fact]
    public async Task IsEligible_WhenLatestDecisionIsRejected_ReturnsFalse()
    {
        var store = new InMemoryApplicationDecisionStore();
        var reviews = new InMemoryPrePlacementReviewStore();
        var decisions = new ApplicationDecisionService(
            new AuthorizationService(),
            store);
        var applicationId = Guid.NewGuid();
        decisions.Reject(applicationId.ToString(), Role.Staff, "Incomplete paperwork");
        var policy = new ApprovedApplicationEligibilityPolicy(store, reviews);

        var eligible = await policy.IsEligibleAsync(applicationId);

        Assert.False(eligible);
    }

    [Fact]
    public async Task IsEligible_WhenNoDecisionExists_ReturnsFalse()
    {
        var store = new InMemoryApplicationDecisionStore();
        var reviews = new InMemoryPrePlacementReviewStore();
        var policy = new ApprovedApplicationEligibilityPolicy(store, reviews);

        var eligible = await policy.IsEligibleAsync(Guid.NewGuid());

        Assert.False(eligible);
    }

    [Fact]
    public async Task Finalize_WhenApprovedByStaff_ConfirmsPlacementOnceUnderCompetition()
    {
        var store = new InMemoryApplicationDecisionStore();
        var reviews = new InMemoryPrePlacementReviewStore();
        var decisions = new ApplicationDecisionService(
            new AuthorizationService(),
            store);
        var animalId = Guid.NewGuid();
        var approvedApp = Guid.NewGuid();
        var otherApp = Guid.NewGuid();
        decisions.Approve(approvedApp.ToString(), Role.Staff, "Eligible household");
        decisions.Approve(otherApp.ToString(), Role.Staff, "Also eligible");
        SaveClearedReview(reviews, approvedApp);
        SaveClearedReview(reviews, otherApp);

        var repository = new InMemoryPlacementRepository();
        var service = new PlacementFinalizationService(
            new ApprovedApplicationEligibilityPolicy(store, reviews),
            repository);
        var confirmedAt = DateTimeOffset.Parse("2026-12-03T09:00:00Z");

        var first = await service.FinalizeAsync(
            animalId,
            approvedApp,
            confirmedAt);
        await Assert.ThrowsAsync<DuplicateConfirmedPlacementException>(
            () => service.FinalizeAsync(animalId, otherApp, confirmedAt));

        Assert.Equal(PlacementStatus.Confirmed, first.Status);
        Assert.Equal(approvedApp, first.ApplicationId);
    }

    private static void SaveClearedReview(IPrePlacementReviewStore reviews, Guid applicationId) =>
        reviews.Save(new PrePlacementReviewRecord(
            applicationId,
            PrePlacementReviewOutcome.Cleared,
            Role.Staff,
            "Final check passed",
            DateTimeOffset.Parse("2026-12-03T08:00:00Z")));
}
