using System.Collections.Concurrent;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Authorization;
using PetAdoption.Core.Decisions;
using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Acceptance;

public sealed class CriticalWorkflowTests
{
    [Fact]
    public async Task CriticalPath_SubmittedApplicationApprovedByStaff_FinalizesPlacementOnce()
    {
        var applicationStore = new TestApplicationStore();
        var decisionStore = new InMemoryApplicationDecisionStore();
        var reviewStore = new InMemoryPrePlacementReviewStore();
        var workflow = new ApplicationWorkflow(applicationStore);
        var eligibilityPolicy = new ApprovedApplicationEligibilityPolicy(decisionStore, reviewStore);
        var placementRepository = new InMemoryPlacementRepository();
        var finalizationService = new PlacementFinalizationService(eligibilityPolicy, placementRepository);

        var animalId = Guid.NewGuid();
        var applicationId = Guid.NewGuid();
        var application = new AdoptionApplication(
            applicationId,
            animalId,
            "adopter@example.com",
            "Fenced yard and prior experience",
            DateTimeOffset.UtcNow);

        Assert.True(applicationStore.TryAdd(application));
        Assert.Equal(ApplicationStatus.Submitted, applicationStore.Get(applicationId)!.Status);

        workflow.Transition(applicationStore.Get(applicationId)!, ApplicationStatus.UnderReview);
        Assert.Equal(ApplicationStatus.UnderReview, applicationStore.Get(applicationId)!.Status);

        workflow.Transition(applicationStore.Get(applicationId)!, ApplicationStatus.Approved);
        Assert.Equal(ApplicationStatus.Approved, applicationStore.Get(applicationId)!.Status);

        decisionStore.Save(new DecisionRecord(
            applicationId.ToString(),
            DecisionOutcome.Approved,
            Role.Staff,
            "Verified home environment and references.",
            DateTimeOffset.UtcNow));
        reviewStore.Save(new PrePlacementReviewRecord(
            applicationId,
            PrePlacementReviewOutcome.Cleared,
            Role.Staff,
            "Final check passed.",
            DateTimeOffset.UtcNow));

        var confirmedAt = new DateTimeOffset(2026, 12, 15, 19, 0, 0, TimeSpan.Zero);
        var placement = await finalizationService.FinalizeAsync(animalId, applicationId, confirmedAt);

        Assert.Equal(animalId, placement.AnimalId);
        Assert.Equal(applicationId, placement.ApplicationId);
        Assert.Equal(PlacementStatus.Confirmed, placement.Status);
        Assert.Equal(confirmedAt, placement.ConfirmedAt);

        var secondApplicationId = Guid.NewGuid();
        var secondApplication = new AdoptionApplication(
            secondApplicationId,
            animalId,
            "second.adopter@example.com",
            "Second applicant",
            DateTimeOffset.UtcNow);
        Assert.True(applicationStore.TryAdd(secondApplication));
        workflow.Transition(secondApplication, ApplicationStatus.UnderReview);
        workflow.Transition(applicationStore.Get(secondApplicationId)!, ApplicationStatus.Approved);
        decisionStore.Save(new DecisionRecord(
            secondApplicationId.ToString(),
            DecisionOutcome.Approved,
            Role.Staff,
            "Eligible backup applicant.",
            DateTimeOffset.UtcNow));
        reviewStore.Save(new PrePlacementReviewRecord(
            secondApplicationId,
            PrePlacementReviewOutcome.Cleared,
            Role.Staff,
            "Final check passed.",
            DateTimeOffset.UtcNow));

        await Assert.ThrowsAsync<DuplicateConfirmedPlacementException>(() =>
            finalizationService.FinalizeAsync(animalId, secondApplicationId, confirmedAt.AddMinutes(5)));
    }

    [Fact]
    public async Task CriticalPath_UnapprovedOrRejectedApplication_CannotBeFinalizedForPlacement()
    {
        var applicationStore = new TestApplicationStore();
        var decisionStore = new InMemoryApplicationDecisionStore();
        var reviewStore = new InMemoryPrePlacementReviewStore();
        var workflow = new ApplicationWorkflow(applicationStore);
        var eligibilityPolicy = new ApprovedApplicationEligibilityPolicy(decisionStore, reviewStore);
        var placementRepository = new InMemoryPlacementRepository();
        var finalizationService = new PlacementFinalizationService(eligibilityPolicy, placementRepository);

        var animalId = Guid.NewGuid();
        var applicationId = Guid.NewGuid();
        var application = new AdoptionApplication(
            applicationId,
            animalId,
            "pending.user@example.com",
            "Apartment home",
            DateTimeOffset.UtcNow);

        Assert.True(applicationStore.TryAdd(application));

        await Assert.ThrowsAsync<IneligiblePlacementApplicationException>(() =>
            finalizationService.FinalizeAsync(animalId, applicationId, DateTimeOffset.UtcNow));

        workflow.Transition(applicationStore.Get(applicationId)!, ApplicationStatus.UnderReview);
        workflow.Transition(applicationStore.Get(applicationId)!, ApplicationStatus.Rejected);
        Assert.Equal(ApplicationStatus.Rejected, applicationStore.Get(applicationId)!.Status);

        decisionStore.Save(new DecisionRecord(
            applicationId.ToString(),
            DecisionOutcome.Rejected,
            Role.Staff,
            "Insufficient housing suitability.",
            DateTimeOffset.UtcNow));

        await Assert.ThrowsAsync<IneligiblePlacementApplicationException>(() =>
            finalizationService.FinalizeAsync(animalId, applicationId, DateTimeOffset.UtcNow));

        Assert.Throws<InvalidApplicationStatusTransitionException>(() =>
            workflow.Transition(applicationStore.Get(applicationId)!, ApplicationStatus.Approved));
    }

    [Fact]
    public void CriticalPath_DuplicateActiveApplicationForSameAnimalAndApplicant_IsBlocked()
    {
        var applicationStore = new TestApplicationStore();
        var animalId = Guid.NewGuid();

        var first = new AdoptionApplication(
            Guid.NewGuid(),
            animalId,
            "same.applicant@example.com",
            "First submission",
            DateTimeOffset.UtcNow);

        var duplicate = new AdoptionApplication(
            Guid.NewGuid(),
            animalId,
            "same.applicant@example.com",
            "Duplicate submission",
            DateTimeOffset.UtcNow);

        Assert.True(applicationStore.TryAdd(first));
        Assert.False(applicationStore.TryAdd(duplicate));
    }

    private sealed class TestApplicationStore : IApplicationStore
    {
        private readonly ConcurrentDictionary<Guid, AdoptionApplication> _items = new();

        public IReadOnlyCollection<AdoptionApplication> Applications => _items.Values.ToArray();

        public AdoptionApplication? Get(Guid id) =>
            _items.TryGetValue(id, out var existing) ? existing : null;

        public bool TryAdd(AdoptionApplication application)
        {
            var hasDuplicateActive = _items.Values.Any(existing =>
                existing.AnimalId == application.AnimalId &&
                string.Equals(existing.ContactEmail.Trim(), application.ContactEmail.Trim(), StringComparison.OrdinalIgnoreCase) &&
                existing.Status is ApplicationStatus.Submitted or ApplicationStatus.UnderReview);

            return !hasDuplicateActive && _items.TryAdd(application.Id, application);
        }

        public bool TryUpdateStatus(AdoptionApplication application, string target)
        {
            if (!_items.TryGetValue(application.Id, out var current))
            {
                return false;
            }

            if (!string.Equals(current.Status, application.Status, StringComparison.Ordinal))
            {
                return false;
            }

            return _items.TryUpdate(application.Id, current with { Status = target }, current);
        }
    }
}
