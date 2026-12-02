namespace PetAdoption.Api.Placement;

public sealed class PlacementEligibilityUnavailableException()
    : InvalidOperationException(
        "Placement eligibility is unavailable until the application review integration is configured.");
