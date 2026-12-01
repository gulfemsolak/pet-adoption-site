namespace PetAdoption.Api.Placement;

public sealed record FinalizePlacementRequest(
    Guid AnimalId,
    Guid ApplicationId);
