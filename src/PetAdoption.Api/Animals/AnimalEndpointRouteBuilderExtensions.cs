namespace PetAdoption.Api.Animals;

public static class AnimalEndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapAnimalEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(
                "/api/animals",
                () => Results.StatusCode(StatusCodes.Status501NotImplemented))
            .WithName("ListAnimals");

        endpoints.MapGet(
                "/api/animals/{id:guid}",
                (Guid id) => Results.StatusCode(StatusCodes.Status501NotImplemented))
            .WithName("GetAnimal");

        return endpoints;
    }
}
