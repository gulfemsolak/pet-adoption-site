using PetAdoption.Core.Placement;

namespace PetAdoption.Api.Placement;

public sealed record PlacementResponse(
    Guid AnimalId,
    Guid ApplicationId,
    string Status,
    DateTimeOffset ConfirmedAt)
{
    public static PlacementResponse From(PlacementRecord placement)
    {
        return new PlacementResponse(
            placement.AnimalId,
            placement.ApplicationId,
            placement.Status.ToString(),
            placement.ConfirmedAt
                ?? throw new InvalidOperationException(
                    "A confirmed placement must have a confirmation time."));
    }
}
