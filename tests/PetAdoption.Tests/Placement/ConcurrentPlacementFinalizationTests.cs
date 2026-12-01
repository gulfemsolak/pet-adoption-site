using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Placement;

public class ConcurrentPlacementFinalizationTests
{
    [Fact]
    public async Task FinalizeAsync_WhenTwentyRequestsTargetOneAnimal_ConfirmsExactlyOne()
    {
        var repository = new InMemoryPlacementRepository();
        var service = new PlacementFinalizationService(
            new AlwaysEligiblePolicy(),
            repository);
        var animalId = Guid.NewGuid();

        var attempts = Enumerable.Range(0, 20)
            .Select(index => TryFinalizeAsync(
                service,
                animalId,
                CreateApplicationId(index)))
            .ToArray();

        var results = await Task.WhenAll(attempts);

        Assert.Single(results, result => result.IsConfirmed);
        Assert.Equal(
            19,
            results.Count(result => result.IsDuplicate));
    }

    private static async Task<AttemptResult> TryFinalizeAsync(
        PlacementFinalizationService service,
        Guid animalId,
        Guid applicationId)
    {
        try
        {
            await service.FinalizeAsync(
                animalId,
                applicationId,
                DateTimeOffset.UtcNow);
            return new AttemptResult(IsConfirmed: true, IsDuplicate: false);
        }
        catch (DuplicateConfirmedPlacementException)
        {
            return new AttemptResult(IsConfirmed: false, IsDuplicate: true);
        }
    }

    private static Guid CreateApplicationId(int index)
    {
        var bytes = new byte[16];
        BitConverter.GetBytes(index + 1).CopyTo(bytes, 0);
        return new Guid(bytes);
    }

    private sealed class AlwaysEligiblePolicy : IPlacementEligibilityPolicy
    {
        public Task<bool> IsEligibleAsync(
            Guid applicationId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(true);
        }
    }

    private sealed record AttemptResult(
        bool IsConfirmed,
        bool IsDuplicate);
}
