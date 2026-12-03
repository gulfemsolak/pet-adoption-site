namespace PetAdoption.Core.Animals;

public interface IAnimalRepository
{
    Task AddAsync(
        Animal animal,
        CancellationToken cancellationToken = default);

    Task<Animal?> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically replaces the stored animal with the result of
    /// <paramref name="update"/>. Returns null when the id is unknown.
    /// If <paramref name="update"/> throws, the stored animal is unchanged.
    /// </summary>
    Task<Animal?> TryUpdateAsync(
        Guid id,
        Func<Animal, Animal> update,
        CancellationToken cancellationToken = default);
}
