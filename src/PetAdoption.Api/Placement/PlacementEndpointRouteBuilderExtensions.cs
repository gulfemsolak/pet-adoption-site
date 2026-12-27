using PetAdoption.Core.Placement;

namespace PetAdoption.Api.Placement;

public static class PlacementEndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapPlacementEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(
                "/api/placements",
                FinalizePlacementAsync)
            .WithName("FinalizePlacement")
            .Produces<PlacementResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return endpoints;
    }

    private static async Task<IResult> FinalizePlacementAsync(
        FinalizePlacementRequest request,
        PlacementFinalizationService service,
        TimeProvider timeProvider,
        CancellationToken cancellationToken)
    {
        var validationErrors = Validate(request);
        if (validationErrors.Count > 0)
        {
            return Results.ValidationProblem(validationErrors);
        }

        try
        {
            var placement = await service.FinalizeAsync(
                request.AnimalId,
                request.ApplicationId,
                timeProvider.GetUtcNow(),
                cancellationToken);

            return Results.Created(
                "/api/placements",
                PlacementResponse.From(placement));
        }
        catch (IneligiblePlacementApplicationException exception)
        {
            return Problem(
                StatusCodes.Status422UnprocessableEntity,
                exception.Reason switch
                {
                    PlacementBlockReason.ReviewMissing => "review_required",
                    PlacementBlockReason.ReviewNotCleared => "review_not_cleared",
                    _ => "ineligible_application"
                },
                exception.Message);
        }
        catch (DuplicateConfirmedPlacementException exception)
        {
            return Problem(
                StatusCodes.Status409Conflict,
                "duplicate_placement",
                exception.Message);
        }
        catch (PlacementEligibilityUnavailableException exception)
        {
            return Problem(
                StatusCodes.Status503ServiceUnavailable,
                "placement_eligibility_unavailable",
                exception.Message);
        }
    }

    private static Dictionary<string, string[]> Validate(
        FinalizePlacementRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (request.AnimalId == Guid.Empty)
        {
            errors[nameof(request.AnimalId)] =
                ["AnimalId must not be empty."];
        }

        if (request.ApplicationId == Guid.Empty)
        {
            errors[nameof(request.ApplicationId)] =
                ["ApplicationId must not be empty."];
        }

        return errors;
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
