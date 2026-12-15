using PetAdoption.Core.Applications;
using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Acceptance;

public sealed class CriticalWorkflowTests
{
    [Fact]
    public async Task CriticalPath_SubmittedApplicationApprovedByStaff_FinalizesPlacementOnce()
    {
        var applicationStore = new InMemoryApplicationStore();
        var workflow = new ApplicationWorkflow(applicationStore);
        var eligibilityPolicy = new ApprovedApplicationEligibilityPolicy(applicationStore);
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
        Assert.Equal("Submitted", application.Status);

        workflow.Transition(application, "InReview");
        Assert.Equal("InReview", application.Status);

        workflow.Transition(application, "Approved");
        Assert.Equal("Approved", application.Status);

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
        workflow.Transition(secondApplication, "Approved");

        await Assert.ThrowsAsync<DuplicateConfirmedPlacementException>(() =>
            finalizationService.FinalizeAsync(animalId, secondApplicationId, confirmedAt.AddMinutes(5)));
    }

    [Fact]
    public async Task CriticalPath_UnapprovedOrRejectedApplication_CannotBeFinalizedForPlacement()
    {
        var applicationStore = new InMemoryApplicationStore();
        var workflow = new ApplicationWorkflow(applicationStore);
        var eligibilityPolicy = new ApprovedApplicationEligibilityPolicy(applicationStore);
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

        workflow.Transition(application, "Rejected");
        Assert.Equal("Rejected", application.Status);

        await Assert.ThrowsAsync<IneligiblePlacementApplicationException>(() =>
            finalizationService.FinalizeAsync(animalId, applicationId, DateTimeOffset.UtcNow));

        Assert.Throws<InvalidApplicationStatusTransitionException>(() =>
            workflow.Transition(application, "Approved"));
    }

    [Fact]
    public void CriticalPath_DuplicateActiveApplicationForSameAnimalAndApplicant_IsBlocked()
    {
        var applicationStore = new InMemoryApplicationStore();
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
}
