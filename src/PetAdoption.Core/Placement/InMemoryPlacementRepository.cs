using System.Collections.Concurrent;

namespace PetAdoption.Core.Placement;

/// <summary>
/// Thread-safe repository used until the persistent database adapter is added.
/// The database adapter must enforce the same animal-level unique constraint.
/// </summary>
public sealed class InMemoryPlacementRepository : IPlacementRepository
{
    private readonly ConcurrentDictionary<Guid, PlacementRecord>
        confirmedPlacementsByAnimal = new();

    public Task<bool> TryAddConfirmedAsync(
        PlacementRecord placement,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(placement);
        cancellationToken.ThrowIfCancellationRequested();

        if (placement.Status != PlacementStatus.Confirmed)
        {
            throw new ArgumentException(
                "Only confirmed placements can be stored.",
                nameof(placement));
        }

        var wasAdded = confirmedPlacementsByAnimal.TryAdd(
            placement.AnimalId,
            placement);

        return Task.FromResult(wasAdded);
    }
}
