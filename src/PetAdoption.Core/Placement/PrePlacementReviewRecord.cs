using PetAdoption.Core.Authorization;

namespace PetAdoption.Core.Placement;

/// <summary>The additional staff review required before a placement (PLC-SR-04, PLC-SR-05).</summary>
public sealed record PrePlacementReviewRecord(
    Guid ApplicationId,
    PrePlacementReviewOutcome Outcome,
    Role ReviewedByRole,
    string Reason,
    DateTimeOffset ReviewedAtUtc);
