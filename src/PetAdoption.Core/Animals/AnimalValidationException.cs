namespace PetAdoption.Core.Animals;

public sealed class AnimalValidationException(
    IReadOnlyDictionary<string, string> errors)
    : ArgumentException(
        "Animal record is invalid: " + string.Join(" ", errors.Values))
{
    public IReadOnlyDictionary<string, string> Errors { get; } = errors;
}
