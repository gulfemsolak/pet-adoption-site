namespace PetAdoption.Core.Applications;

public sealed record AdoptionApplication(
    Guid Id,
    Guid AnimalId,
    string ContactEmail,
    string Reason,
    DateTimeOffset SubmittedAt)
{
    public string Status { get; init; } = ApplicationStatus.Submitted;
}
