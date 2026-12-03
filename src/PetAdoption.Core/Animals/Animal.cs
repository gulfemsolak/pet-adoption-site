namespace PetAdoption.Core.Animals;

public sealed record Animal(
    Guid Id,
    string Name,
    string Species,
    int AgeInYears,
    string? Description)
{
    public AnimalStatus Status => throw new NotImplementedException();
}
