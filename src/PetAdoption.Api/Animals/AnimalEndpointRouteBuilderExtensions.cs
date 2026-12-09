using PetAdoption.Core.Animals;

namespace PetAdoption.Api.Animals;

public static class AnimalEndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapAnimalEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/animals", ListAvailableAnimalsAsync)
            .WithName("ListAnimals")
            .Produces<AnimalResponse[]>();

        endpoints.MapGet("/api/animals/{id:guid}", GetAnimalAsync)
            .WithName("GetAnimal")
            .Produces<AnimalResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static async Task<IResult> ListAvailableAnimalsAsync(
        AnimalService service,
        CancellationToken cancellationToken)
    {
        var animals = await service.ListAsync(
            AnimalStatus.Available,
            cancellationToken);

        return Results.Ok(animals.Select(AnimalResponse.From).ToArray());
    }

    private static async Task<IResult> GetAnimalAsync(
        Guid id,
        AnimalService service,
        CancellationToken cancellationToken)
    {
        try
        {
            var animal = await service.GetAsync(id, cancellationToken);
            return Results.Ok(AnimalResponse.From(animal));
        }
        catch (AnimalNotFoundException exception)
        {
            return Problem(
                StatusCodes.Status404NotFound,
                "animal_not_found",
                exception.Message);
        }
    }

    private static IResult Problem(
        int statusCode,
        string code,
        string detail)
    {
        return Results.Problem(
            statusCode: statusCode,
            detail: detail,
            extensions: new Dictionary<string, object?>
            {
                ["code"] = code
            });
    }
}
