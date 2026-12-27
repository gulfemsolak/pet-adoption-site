namespace PetAdoption.Core.Placement;

/// <summary>Why the eligibility policy refused a placement.</summary>
public enum PlacementBlockReason
{
    ApplicationNotApproved,
    ReviewMissing,
    ReviewNotCleared
}
