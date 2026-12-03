namespace PetAdoption.Core.Animals;

/// <summary>
/// The single source of truth for animal status rules.
/// Adopted is terminal and can only be reached through placement
/// finalization (<see cref="IAnimalAdoptionRecorder"/>), never by staff.
/// </summary>
public static class AnimalStatusTransitions
{
    private static readonly HashSet<(AnimalStatus From, AnimalStatus To)>
        StaffTransitions =
        [
            (AnimalStatus.Available, AnimalStatus.OnHold),
            (AnimalStatus.Available, AnimalStatus.Withdrawn),
            (AnimalStatus.OnHold, AnimalStatus.Available),
            (AnimalStatus.OnHold, AnimalStatus.Withdrawn),
            (AnimalStatus.Withdrawn, AnimalStatus.Available),
        ];

    private static readonly HashSet<(AnimalStatus From, AnimalStatus To)>
        AdoptionTransitions =
        [
            (AnimalStatus.Available, AnimalStatus.Adopted),
            (AnimalStatus.OnHold, AnimalStatus.Adopted),
        ];

    public static bool IsAllowedForStaff(AnimalStatus from, AnimalStatus to)
        => StaffTransitions.Contains((from, to));

    public static bool IsAllowedForAdoption(AnimalStatus from)
        => AdoptionTransitions.Contains((from, AnimalStatus.Adopted));
}
