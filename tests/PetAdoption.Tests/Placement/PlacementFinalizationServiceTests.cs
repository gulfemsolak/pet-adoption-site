using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Placement;

public class PlacementFinalizationServiceTests
{
    [Fact]
    public async Task FinalizeAsync_WhenApplicationIsEligible_ConfirmsPlacement()
    {
        var eligibility = new StubEligibilityPolicy(isEligible: true);
        var repository = new StubPlacementRepository(canAdd: true);
        var service = new PlacementFinalizationService(
            eligibility,
            repository);
        var animalId = Guid.NewGuid();
        var applicationId = Guid.NewGuid();
        var confirmedAt = DateTimeOffset.Parse("2026-12-09T12:00:00Z");

        var placement = await service.FinalizeAsync(
            animalId,
            applicationId,
            confirmedAt);

        Assert.Equal(PlacementStatus.Confirmed, placement.Status);
        Assert.Equal(animalId, placement.AnimalId);
        Assert.Equal(applicationId, placement.ApplicationId);
        Assert.Equal(confirmedAt, placement.ConfirmedAt);
        Assert.Same(placement, repository.LastPlacement);
    }

    [Fact]
    public async Task FinalizeAsync_WhenApplicationIsNotEligible_RejectsPlacement()
    {
        var service = new PlacementFinalizationService(
            new StubEligibilityPolicy(isEligible: false),
            new StubPlacementRepository(canAdd: true));

        await Assert.ThrowsAsync<IneligiblePlacementApplicationException>(
            () => service.FinalizeAsync(
                Guid.NewGuid(),
                Guid.NewGuid(),
                DateTimeOffset.UtcNow));
    }

    [Fact]
    public async Task FinalizeAsync_WhenAnimalAlreadyHasConfirmedPlacement_RejectsDuplicate()
    {
        var animalId = Guid.NewGuid();
        var service = new PlacementFinalizationService(
            new StubEligibilityPolicy(isEligible: true),
            new StubPlacementRepository(canAdd: false));

        var exception =
            await Assert.ThrowsAsync<DuplicateConfirmedPlacementException>(
                () => service.FinalizeAsync(
                    animalId,
                    Guid.NewGuid(),
                    DateTimeOffset.UtcNow));

        Assert.Equal(animalId, exception.AnimalId);
    }

    private sealed class StubEligibilityPolicy(bool isEligible)
        : IPlacementEligibilityPolicy
    {
        public Task<bool> IsEligibleAsync(
            Guid applicationId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(isEligible);
        }
    }

    private sealed class StubPlacementRepository(bool canAdd)
        : IPlacementRepository
    {
        public PlacementRecord? LastPlacement { get; private set; }

        public Task<bool> TryAddConfirmedAsync(
            PlacementRecord placement,
            CancellationToken cancellationToken = default)
        {
            if (canAdd)
            {
                LastPlacement = placement;
            }

            return Task.FromResult(canAdd);
        }
    }
}
