namespace PetAdoption.Core.Animals;

public sealed class InMemoryAnimalRepository : IAnimalRepository
{
    public int Count => throw new NotImplementedException();

    public Task AddAsync(
        Animal animal,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<Animal?> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<bool> TryUpdateAsync(
        Animal animal,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
