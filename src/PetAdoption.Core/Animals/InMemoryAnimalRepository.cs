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

    public Task<IReadOnlyList<Animal>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<Animal> animals = animalsById.Values
            .OrderBy(animal => animal.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(animal => animal.Id)
            .ToArray();
        return Task.FromResult(animals);
    }

    public Task<Animal?> TryUpdateAsync(
        Guid id,
        Func<Animal, Animal> update,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(update);
        cancellationToken.ThrowIfCancellationRequested();

        while (animalsById.TryGetValue(id, out var current))
        {
            var updated = update(current);
            if (updated.Id != id)
            {
                throw new InvalidOperationException(
                    "An update cannot change the animal Id.");
            }

            if (animalsById.TryUpdate(id, updated, current))
            {
                return Task.FromResult<Animal?>(updated);
            }
        }

        return Task.FromResult<Animal?>(null);
    }
}
