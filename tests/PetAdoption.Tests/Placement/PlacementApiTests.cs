using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Placement;

public class PlacementApiTests
{
    [Fact]
    public async Task Finalize_WhenApplicationIsEligible_ReturnsCreatedPlacement()
    {
        await using var factory = CreateFactory(isEligible: true);
        using var client = factory.CreateClient();
        var request = CreateRequest();

        using var response = await client.PostAsJsonAsync(
            "/api/placements",
            request);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(
            request.AnimalId,
            body.GetProperty("animalId").GetGuid());
        Assert.Equal(
            request.ApplicationId,
            body.GetProperty("applicationId").GetGuid());
        Assert.Equal("Confirmed", body.GetProperty("status").GetString());
        Assert.NotEqual(
            default,
            body.GetProperty("confirmedAt").GetDateTimeOffset());
    }

    [Fact]
    public async Task Finalize_WhenAnimalIdIsEmpty_ReturnsValidationProblem()
    {
        await using var factory = CreateFactory(isEligible: true);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/placements",
            new FinalizeRequest(Guid.Empty, Guid.NewGuid()));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Finalize_WhenApplicationIsIneligible_ReturnsUnprocessableEntity()
    {
        await using var factory = CreateFactory(isEligible: false);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/placements",
            CreateRequest());
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            HttpStatusCode.UnprocessableEntity,
            response.StatusCode);
        Assert.Equal(
            "ineligible_application",
            body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Finalize_WhenAnimalAlreadyPlaced_ReturnsConflict()
    {
        await using var factory = CreateFactory(isEligible: true);
        using var client = factory.CreateClient();
        var firstRequest = CreateRequest();
        var secondRequest = new FinalizeRequest(
            firstRequest.AnimalId,
            Guid.NewGuid());

        using var firstResponse = await client.PostAsJsonAsync(
            "/api/placements",
            firstRequest);
        using var secondResponse = await client.PostAsJsonAsync(
            "/api/placements",
            secondRequest);
        var body =
            await secondResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
        Assert.Equal(
            "duplicate_placement",
            body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Finalize_WhenTwentyRequestsTargetOneAnimal_ReturnsOneCreated()
    {
        await using var factory = CreateFactory(isEligible: true);
        using var client = factory.CreateClient();
        var animalId = Guid.NewGuid();

        var requests = Enumerable.Range(0, 20)
            .Select(_ => client.PostAsJsonAsync(
                "/api/placements",
                new FinalizeRequest(animalId, Guid.NewGuid())))
            .ToArray();

        var responses = await Task.WhenAll(requests);

        try
        {
            Assert.Single(
                responses,
                response => response.StatusCode == HttpStatusCode.Created);
            Assert.Equal(
                19,
                responses.Count(
                    response =>
                        response.StatusCode == HttpStatusCode.Conflict));
        }
        finally
        {
            foreach (var response in responses)
            {
                response.Dispose();
            }
        }
    }

    [Fact]
    public async Task Finalize_WhenEligibilityIntegrationIsMissing_ReturnsServiceUnavailable()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/placements",
            CreateRequest());
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            HttpStatusCode.ServiceUnavailable,
            response.StatusCode);
        Assert.Equal(
            "placement_eligibility_unavailable",
            body.GetProperty("code").GetString());
    }

    private static WebApplicationFactory<Program> CreateFactory(
        bool isEligible)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IPlacementEligibilityPolicy>();
                    services.AddSingleton<IPlacementEligibilityPolicy>(
                        new StubEligibilityPolicy(isEligible));
                }));
    }

    private static FinalizeRequest CreateRequest()
    {
        return new FinalizeRequest(Guid.NewGuid(), Guid.NewGuid());
    }

    private sealed record FinalizeRequest(
        Guid AnimalId,
        Guid ApplicationId);

    private sealed class StubEligibilityPolicy(bool isEligible)
        : IPlacementEligibilityPolicy
    {
        public Task<bool> IsEligibleAsync(
            Guid applicationId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(isEligible);
        }
    }
}
