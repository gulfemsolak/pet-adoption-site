using PetAdoption.Core.Animals;

namespace PetAdoption.Api.Animals;

/// <summary>
/// Public view of an animal: only the fields an applicant may see.
/// </summary>
public sealed record AnimalResponse(
    Guid Id,
    string Name,
    string Species,
    int AgeInYears,
    string? Description,
    string Status)
{
    public static AnimalResponse From(Animal animal)
    {
        return new AnimalResponse(
            animal.Id,
            animal.Name,
            animal.Species,
            animal.AgeInYears,
            animal.Description,
            animal.Status.ToString());
    }
}
