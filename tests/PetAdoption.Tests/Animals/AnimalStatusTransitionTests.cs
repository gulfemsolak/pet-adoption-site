using PetAdoption.Core.Animals;

namespace PetAdoption.Tests.Animals;

public class AnimalStatusTransitionTests
{
    private readonly InMemoryAnimalRepository repository = new();
    private readonly AnimalService service;

    public AnimalStatusTransitionTests()
    {
        service = new AnimalService(repository);
    }

    [Fact]
    public async Task CreateAsync_WhenAnimalIsNew_StartsAsAvailable()
    {
        var animal = await service.CreateAsync("Pamuk", "Cat", 2);

        Assert.Equal(AnimalStatus.Available, animal.Status);
        Assert.Equal(
            AnimalStatus.Available,
            (await repository.GetAsync(animal.Id))!.Status);
    }

    [Theory]
    [InlineData(AnimalStatus.Available, AnimalStatus.OnHold)]
    [InlineData(AnimalStatus.Available, AnimalStatus.Withdrawn)]
    [InlineData(AnimalStatus.OnHold, AnimalStatus.Available)]
    [InlineData(AnimalStatus.OnHold, AnimalStatus.Withdrawn)]
    [InlineData(AnimalStatus.Withdrawn, AnimalStatus.Available)]
    public async Task ChangeStatusAsync_WhenTransitionIsAllowed_StoresNewStatus(
        AnimalStatus from,
        AnimalStatus to)
    {
        var animal = await CreateAnimalWithStatusAsync(from);

        var changed = await service.ChangeStatusAsync(animal.Id, to);

        Assert.Equal(to, changed.Status);
        Assert.Equal(to, await GetStoredStatusAsync(animal.Id));
    }

    [Theory]
    [InlineData(AnimalStatus.Withdrawn, AnimalStatus.OnHold)]
    [InlineData(AnimalStatus.Adopted, AnimalStatus.Available)]
    [InlineData(AnimalStatus.Adopted, AnimalStatus.OnHold)]
    [InlineData(AnimalStatus.Adopted, AnimalStatus.Withdrawn)]
    [InlineData(AnimalStatus.Available, AnimalStatus.Available)]
    [InlineData(AnimalStatus.OnHold, AnimalStatus.OnHold)]
    [InlineData(AnimalStatus.Withdrawn, AnimalStatus.Withdrawn)]
    public async Task ChangeStatusAsync_WhenTransitionIsNotAllowed_ThrowsAndKeepsStatus(
        AnimalStatus from,
        AnimalStatus to)
    {
        var animal = await CreateAnimalWithStatusAsync(from);

        var exception =
            await Assert.ThrowsAsync<InvalidAnimalStatusTransitionException>(
                () => service.ChangeStatusAsync(animal.Id, to));

        Assert.Equal(from, exception.CurrentStatus);
        Assert.Equal(to, exception.RequestedStatus);
        Assert.Contains($"from {from} to {to}", exception.Message);
        Assert.Equal(from, await GetStoredStatusAsync(animal.Id));
    }

    [Theory]
    [InlineData(AnimalStatus.Available)]
    [InlineData(AnimalStatus.OnHold)]
    [InlineData(AnimalStatus.Withdrawn)]
    public async Task ChangeStatusAsync_WhenStaffRequestsAdopted_ThrowsAndKeepsStatus(
        AnimalStatus from)
    {
        var animal = await CreateAnimalWithStatusAsync(from);

        await Assert.ThrowsAsync<InvalidAnimalStatusTransitionException>(
            () => service.ChangeStatusAsync(animal.Id, AnimalStatus.Adopted));

        Assert.Equal(from, await GetStoredStatusAsync(animal.Id));
    }

    [Theory]
    [InlineData(AnimalStatus.Available)]
    [InlineData(AnimalStatus.OnHold)]
    public async Task MarkAdoptedAsync_WhenAnimalIsAvailableOrOnHold_SetsAdopted(
        AnimalStatus from)
    {
        var animal = await CreateAnimalWithStatusAsync(from);
        IAnimalAdoptionRecorder recorder = service;

        await recorder.MarkAdoptedAsync(animal.Id);

        Assert.Equal(AnimalStatus.Adopted, await GetStoredStatusAsync(animal.Id));
    }

    [Theory]
    [InlineData(AnimalStatus.Withdrawn)]
    [InlineData(AnimalStatus.Adopted)]
    public async Task MarkAdoptedAsync_WhenAnimalIsWithdrawnOrAdopted_ThrowsAndKeepsStatus(
        AnimalStatus from)
    {
        var animal = await CreateAnimalWithStatusAsync(from);
        IAnimalAdoptionRecorder recorder = service;

        var exception =
            await Assert.ThrowsAsync<InvalidAnimalStatusTransitionException>(
                () => recorder.MarkAdoptedAsync(animal.Id));

        Assert.Equal(from, exception.CurrentStatus);
        Assert.Equal(AnimalStatus.Adopted, exception.RequestedStatus);
        Assert.Equal(from, await GetStoredStatusAsync(animal.Id));
    }

    [Fact]
    public async Task ChangeStatusAsync_WhenAnimalDoesNotExist_ThrowsNotFound()
    {
        var unknownId = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<AnimalNotFoundException>(
            () => service.ChangeStatusAsync(unknownId, AnimalStatus.OnHold));

        Assert.Equal(unknownId, exception.AnimalId);
    }

    [Fact]
    public async Task MarkAdoptedAsync_WhenAnimalDoesNotExist_ThrowsNotFound()
    {
        var unknownId = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<AnimalNotFoundException>(
            () => service.MarkAdoptedAsync(unknownId));

        Assert.Equal(unknownId, exception.AnimalId);
    }

    [Theory]
    [InlineData(AnimalStatus.OnHold)]
    [InlineData(AnimalStatus.Withdrawn)]
    [InlineData(AnimalStatus.Adopted)]
    public async Task UpdateAsync_WhenAnimalHasStatus_KeepsCurrentStatus(
        AnimalStatus status)
    {
        var animal = await CreateAnimalWithStatusAsync(status);

        var updated = await service.UpdateAsync(
            animal.Id,
            "Pamuk Hanım",
            "Cat",
            5,
            "Edited details");

        Assert.Equal(status, updated.Status);
        Assert.Equal(status, await GetStoredStatusAsync(animal.Id));
        Assert.Equal("Pamuk Hanım", (await repository.GetAsync(animal.Id))!.Name);
    }

    private async Task<Animal> CreateAnimalWithStatusAsync(AnimalStatus status)
    {
        var animal = await service.CreateAsync("Pamuk", "Cat", 2);

        switch (status)
        {
            case AnimalStatus.Available:
                break;
            case AnimalStatus.Adopted:
                await service.MarkAdoptedAsync(animal.Id);
                break;
            default:
                await service.ChangeStatusAsync(animal.Id, status);
                break;
        }

        return (await repository.GetAsync(animal.Id))!;
    }

    private async Task<AnimalStatus> GetStoredStatusAsync(Guid id)
    {
        return (await repository.GetAsync(id))!.Status;
    }
}
