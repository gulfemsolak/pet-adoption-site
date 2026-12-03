namespace PetAdoption.Core.Animals;

public sealed class AnimalService(IAnimalRepository animalRepository)
{
    public async Task<Animal> CreateAsync(
        string name,
        string species,
        int ageInYears,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(name))
        {
            errors["Name"] = "Name is required.";
        }

        if (string.IsNullOrWhiteSpace(species))
        {
            errors["Species"] = "Species is required.";
        }

        if (ageInYears < 0 || ageInYears > 30)
        {
            errors["AgeInYears"] = "Age must be between 0 and 30 years.";
        }

        if (errors.Count > 0)
        {
            throw new AnimalValidationException(errors);
        }

        var animal = new Animal(
            Guid.NewGuid(),
            name.Trim(),
            species.Trim(),
            ageInYears,
            description?.Trim());

        await animalRepository.AddAsync(animal, cancellationToken);
        return animal;
    }

    public async Task<Animal> UpdateAsync(
        Guid id,
        string name,
        string species,
        int ageInYears,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(name))
        {
            errors["Name"] = "Name is required.";
        }

        if (string.IsNullOrWhiteSpace(species))
        {
            errors["Species"] = "Species is required.";
        }

        if (ageInYears < 0 || ageInYears > 30)
        {
            errors["AgeInYears"] = "Age must be between 0 and 30 years.";
        }

        if (errors.Count > 0)
        {
            throw new AnimalValidationException(errors);
        }

        var animal = new Animal(
            id,
            name.Trim(),
            species.Trim(),
            ageInYears,
            description?.Trim());

        if (!await animalRepository.TryUpdateAsync(animal, cancellationToken))
        {
            throw new AnimalNotFoundException(id);
        }

        return animal;
    }
}
