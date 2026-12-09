using PetAdoption.Core.Animals;

namespace PetAdoption.Tests.Animals;

public class AnimalQueryTests
{
    private readonly InMemoryAnimalRepository repository = new();
    private readonly AnimalService service;

    public AnimalQueryTests()
    {
        service = new AnimalService(repository);
    }

    [Fact]
    public async Task ListAsync_WhenNoAnimalsExist_ReturnsEmptyList()
    {
        var animals = await service.ListAsync();

        Assert.Empty(animals);
    }

    [Fact]
    public async Task ListAsync_WithoutFilter_ReturnsAllAnimalsOrderedByName()
    {
        var zeytin = await service.CreateAsync("Test Dog Zeytin", "Dog", 4);
        var mia = await service.CreateAsync("Test Cat Mia", "Cat", 2);
        var held = await service.CreateAsync("Test Rabbit Bulut", "Rabbit", 1);
        await service.ChangeStatusAsync(held.Id, AnimalStatus.OnHold);

        var animals = await service.ListAsync();

        Assert.Equal(
            [mia.Id, zeytin.Id, held.Id],
            animals.Select(animal => animal.Id));
    }

    [Fact]
    public async Task ListAsync_WithStatusFilter_ReturnsOnlyMatchingAnimals()
    {
        var available = await service.CreateAsync("Test Cat Mia", "Cat", 2);
        var onHold = await service.CreateAsync("Test Dog Zeytin", "Dog", 4);
        var withdrawn = await service.CreateAsync("Test Rabbit Bulut", "Rabbit", 1);
        await service.ChangeStatusAsync(onHold.Id, AnimalStatus.OnHold);
        await service.ChangeStatusAsync(withdrawn.Id, AnimalStatus.Withdrawn);

        var animals = await service.ListAsync(AnimalStatus.Available);

        var listed = Assert.Single(animals);
        Assert.Equal(available.Id, listed.Id);
        Assert.Equal(AnimalStatus.Available, listed.Status);
    }

    [Fact]
    public async Task GetAsync_WhenAnimalExists_ReturnsStoredAnimal()
    {
        var created = await service.CreateAsync(
            "Test Cat Mia",
            "Cat",
            2,
            "Fake calm cat");

        var animal = await service.GetAsync(created.Id);

        Assert.Equal(created, animal);
    }

    [Fact]
    public async Task GetAsync_WhenIdIsUnknown_ThrowsAnimalNotFoundException()
    {
        var unknownId = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<AnimalNotFoundException>(
            () => service.GetAsync(unknownId));

        Assert.Equal(unknownId, exception.AnimalId);
    }
}
