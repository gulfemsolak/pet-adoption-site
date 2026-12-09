using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Animals;
using PetAdoption.Core.Animals;

namespace PetAdoption.Tests.Animals;

/// <summary>
/// Person 1 integration test (PET-4): the animal API over HTTP with the
/// real DI container. Fake data is seeded through the registered
/// <see cref="AnimalService"/>; the development seed is switched off.
/// </summary>
public class AnimalApiTests
{
    private static readonly string[] PublicFields =
        ["id", "name", "species", "ageInYears", "description", "status"];

    [Fact]
    public async Task List_ReturnsOnlyAvailableAnimals()
    {
        await using var factory = CreateFactory();
        var service = factory.Services.GetRequiredService<AnimalService>();
        var available = await service.CreateAsync("Test Cat Mia", "Cat", 2);
        var onHold = await service.CreateAsync("Test Dog Zeytin", "Dog", 4);
        var withdrawn = await service.CreateAsync("Test Rabbit Bulut", "Rabbit", 1);
        await service.ChangeStatusAsync(onHold.Id, AnimalStatus.OnHold);
        await service.ChangeStatusAsync(withdrawn.Id, AnimalStatus.Withdrawn);
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/animals");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var listed = Assert.Single(body.EnumerateArray());
        Assert.Equal(available.Id, listed.GetProperty("id").GetGuid());
        Assert.Equal("Available", listed.GetProperty("status").GetString());
    }

    [Fact]
    public async Task List_WhenStoreIsEmpty_ReturnsOkWithEmptyArray()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/animals");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        Assert.Equal(0, body.GetArrayLength());
    }

    [Fact]
    public async Task Detail_ReturnsOnlyPublicFieldsOfTheAnimal()
    {
        await using var factory = CreateFactory();
        var service = factory.Services.GetRequiredService<AnimalService>();
        var animal = await service.CreateAsync(
            "Test Cat Mia",
            "Cat",
            2,
            "Fake calm indoor cat");
        using var client = factory.CreateClient();

        using var response = await client.GetAsync($"/api/animals/{animal.Id}");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            PublicFields.Order(),
            body.EnumerateObject().Select(property => property.Name).Order());
        Assert.Equal(animal.Id, body.GetProperty("id").GetGuid());
        Assert.Equal("Test Cat Mia", body.GetProperty("name").GetString());
        Assert.Equal("Cat", body.GetProperty("species").GetString());
        Assert.Equal(2, body.GetProperty("ageInYears").GetInt32());
        Assert.Equal(
            "Fake calm indoor cat",
            body.GetProperty("description").GetString());
        Assert.Equal("Available", body.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Detail_WhenIdIsUnknown_ReturnsNotFoundProblem()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync($"/api/animals/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);
    }

    private static WebApplicationFactory<Program> CreateFactory()
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
                builder.UseSetting(AnimalSeedData.SeedSettingKey, "false"));
    }
}
