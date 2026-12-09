namespace PetAdoption.Core.Animals;

public sealed class AnimalService(IAnimalRepository animalRepository)
    : IAnimalAdoptionRecorder
{
    public const int MinAgeInYears = 0;

    public const int MaxAgeInYears = 30;

    public async Task<Animal> CreateAsync(
        string name,
        string species,
        int ageInYears,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var animal = BuildValidAnimal(
            Guid.NewGuid(),
            name,
            species,
            ageInYears,
            description);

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
        var animal = BuildValidAnimal(
            id,
            name,
            species,
            ageInYears,
            description);

        return await animalRepository.TryUpdateAsync(
                id,
                current => animal with { Status = current.Status },
                cancellationToken)
            ?? throw new AnimalNotFoundException(id);
    }

    public async Task<IReadOnlyList<Animal>> ListAsync(
        AnimalStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var animals = await animalRepository.ListAsync(cancellationToken);
        if (status is null)
        {
            return animals;
        }

        return animals.Where(animal => animal.Status == status).ToArray();
    }

    public async Task<Animal> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await animalRepository.GetAsync(id, cancellationToken)
            ?? throw new AnimalNotFoundException(id);
    }

    public Task<Animal> ChangeStatusAsync(
        Guid id,
        AnimalStatus newStatus,
        CancellationToken cancellationToken = default)
    {
        return TransitionAsync(
            id,
            newStatus,
            from => AnimalStatusTransitions.IsAllowedForStaff(from, newStatus),
            cancellationToken);
    }

    public Task MarkAdoptedAsync(
        Guid animalId,
        CancellationToken cancellationToken = default)
    {
        return TransitionAsync(
            animalId,
            AnimalStatus.Adopted,
            AnimalStatusTransitions.IsAllowedForAdoption,
            cancellationToken);
    }

    private async Task<Animal> TransitionAsync(
        Guid id,
        AnimalStatus newStatus,
        Func<AnimalStatus, bool> isAllowedFrom,
        CancellationToken cancellationToken)
    {
        return await animalRepository.TryUpdateAsync(
                id,
                current =>
                {
                    if (!isAllowedFrom(current.Status))
                    {
                        throw new InvalidAnimalStatusTransitionException(
                            current.Status,
                            newStatus);
                    }

                    return current with { Status = newStatus };
                },
                cancellationToken)
            ?? throw new AnimalNotFoundException(id);
    }

    /// <summary>
    /// Validates every field before anything is stored, so a rejected
    /// request never creates or changes an animal record.
    /// </summary>
    private static Animal BuildValidAnimal(
        Guid id,
        string? name,
        string? species,
        int ageInYears,
        string? description)
    {
        var errors = Validate(name, species, ageInYears);
        if (errors.Count > 0)
        {
            throw new AnimalValidationException(errors);
        }

        return new Animal(
            id,
            name!.Trim(),
            species!.Trim(),
            ageInYears,
            description?.Trim());
    }

    private static Dictionary<string, string> Validate(
        string? name,
        string? species,
        int ageInYears)
    {
        var errors = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(name))
        {
            errors[nameof(Animal.Name)] = "Name is required.";
        }

        if (string.IsNullOrWhiteSpace(species))
        {
            errors[nameof(Animal.Species)] = "Species is required.";
        }

        if (ageInYears is < MinAgeInYears or > MaxAgeInYears)
        {
            errors[nameof(Animal.AgeInYears)] =
                $"Age must be between {MinAgeInYears} and {MaxAgeInYears} years.";
        }

        return errors;
    }
}
