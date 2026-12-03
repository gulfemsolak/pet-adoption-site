namespace PetAdoption.Core.Animals;

public sealed class AnimalValidationException(
    IReadOnlyDictionary<string, string> errors)
    : ArgumentException("Animal record is invalid.")
{
    public IReadOnlyDictionary<string, string> Errors { get; } = errors;
}
