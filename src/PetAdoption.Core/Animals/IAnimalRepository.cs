namespace PetAdoption.Core.Animals;

public interface IAnimalRepository
{
    Task AddAsync(
        Animal animal,
        CancellationToken cancellationToken = default);

    Task<Animal?> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> TryUpdateAsync(
        Animal animal,
        CancellationToken cancellationToken = default);
}
