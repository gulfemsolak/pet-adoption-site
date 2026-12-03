using System.Collections.Concurrent;

namespace PetAdoption.Core.Animals;

/// <summary>
/// Thread-safe repository used until the persistent database adapter is added.
/// </summary>
public sealed class InMemoryAnimalRepository : IAnimalRepository
{
    private readonly ConcurrentDictionary<Guid, Animal> animalsById = new();

    public int Count => animalsById.Count;

    public Task AddAsync(
        Animal animal,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(animal);
        cancellationToken.ThrowIfCancellationRequested();

        if (!animalsById.TryAdd(animal.Id, animal))
        {
            throw new ArgumentException(
                $"Animal {animal.Id} already exists.",
                nameof(animal));
        }

        return Task.CompletedTask;
    }

    public Task<Animal?> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        animalsById.TryGetValue(id, out var animal);
        return Task.FromResult(animal);
    }

    public Task<bool> TryUpdateAsync(
        Animal animal,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(animal);
        cancellationToken.ThrowIfCancellationRequested();

        while (animalsById.TryGetValue(animal.Id, out var current))
        {
            if (animalsById.TryUpdate(animal.Id, animal, current))
            {
                return Task.FromResult(true);
            }
        }

        return Task.FromResult(false);
    }
}
