using PetAdoption.Core.Animals;

namespace PetAdoption.Tests.Animals;

public class AnimalServiceTests
{
    private readonly InMemoryAnimalRepository repository = new();
    private readonly AnimalService service;

    public AnimalServiceTests()
    {
        service = new AnimalService(repository);
    }

    [Fact]
    public async Task CreateAsync_WhenInputIsValid_StoresAndReturnsAnimalWithNewId()
    {
        var animal = await service.CreateAsync(
            "  Pamuk  ",
            " Cat ",
            3,
            "Calm indoor cat");

        Assert.NotEqual(Guid.Empty, animal.Id);
        Assert.Equal("Pamuk", animal.Name);
        Assert.Equal("Cat", animal.Species);
        Assert.Equal(3, animal.AgeInYears);
        Assert.Equal("Calm indoor cat", animal.Description);
        Assert.Equal(animal, await repository.GetAsync(animal.Id));
        Assert.Equal(1, repository.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    public async Task CreateAsync_WhenAgeIsAtBoundary_StoresAnimal(int ageInYears)
    {
        var animal = await service.CreateAsync("Karabaş", "Dog", ageInYears);

        Assert.Equal(ageInYears, animal.AgeInYears);
        Assert.Equal(1, repository.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task CreateAsync_WhenNameIsMissing_ThrowsValidationExceptionAndStoresNothing(
        string? name)
    {
        var exception = await Assert.ThrowsAsync<AnimalValidationException>(
            () => service.CreateAsync(name!, "Cat", 2));

        Assert.Equal("Name is required.", exception.Errors["Name"]);
        Assert.Equal(0, repository.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task CreateAsync_WhenSpeciesIsMissing_ThrowsValidationExceptionAndStoresNothing(
        string? species)
    {
        var exception = await Assert.ThrowsAsync<AnimalValidationException>(
            () => service.CreateAsync("Pamuk", species!, 2));

        Assert.Equal("Species is required.", exception.Errors["Species"]);
        Assert.Equal(0, repository.Count);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(31)]
    public async Task CreateAsync_WhenAgeIsOutOfRange_ThrowsValidationExceptionAndStoresNothing(
        int ageInYears)
    {
        var exception = await Assert.ThrowsAsync<AnimalValidationException>(
            () => service.CreateAsync("Pamuk", "Cat", ageInYears));

        Assert.Equal(
            "Age must be between 0 and 30 years.",
            exception.Errors["AgeInYears"]);
        Assert.Equal(0, repository.Count);
    }

    [Fact]
    public async Task CreateAsync_WhenSeveralFieldsAreInvalid_ReportsEveryFieldError()
    {
        var exception = await Assert.ThrowsAsync<AnimalValidationException>(
            () => service.CreateAsync(" ", "", 99));

        Assert.Equal(
            ["AgeInYears", "Name", "Species"],
            exception.Errors.Keys.Order());
        Assert.Contains("Name is required.", exception.Message);
        Assert.Contains("Species is required.", exception.Message);
        Assert.Contains("Age must be between 0 and 30 years.", exception.Message);
        Assert.Equal(0, repository.Count);
    }

    [Fact]
    public async Task UpdateAsync_WhenInputIsValid_ChangesStoredValuesAndKeepsId()
    {
        var original = await service.CreateAsync("Pamuk", "Cat", 2);

        var updated = await service.UpdateAsync(
            original.Id,
            " Pamuk Hanım ",
            "Cat",
            4,
            "Now vaccinated");

        Assert.Equal(original.Id, updated.Id);
        Assert.Equal("Pamuk Hanım", updated.Name);
        Assert.Equal(4, updated.AgeInYears);
        Assert.Equal("Now vaccinated", updated.Description);
        Assert.Equal(updated, await repository.GetAsync(original.Id));
        Assert.Equal(1, repository.Count);
    }

    [Fact]
    public async Task UpdateAsync_WhenInputIsInvalid_ThrowsAndLeavesStoredAnimalUnchanged()
    {
        var original = await service.CreateAsync("Pamuk", "Cat", 2, "Shy");

        await Assert.ThrowsAsync<AnimalValidationException>(
            () => service.UpdateAsync(original.Id, "", "Cat", -5));

        Assert.Equal(original, await repository.GetAsync(original.Id));
    }

    [Fact]
    public async Task UpdateAsync_WhenAnimalDoesNotExist_ThrowsNotFound()
    {
        var unknownId = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<AnimalNotFoundException>(
            () => service.UpdateAsync(unknownId, "Pamuk", "Cat", 2));

        Assert.Equal(unknownId, exception.AnimalId);
        Assert.Equal(0, repository.Count);
    }
}
