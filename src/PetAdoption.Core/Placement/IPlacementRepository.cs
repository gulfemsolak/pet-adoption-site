namespace PetAdoption.Core.Placement;

public interface IPlacementRepository
{
    /// <summary>
    /// Atomically stores a confirmed placement when the animal does not
    /// already have one.
    /// </summary>
    Task<bool> TryAddConfirmedAsync(
        PlacementRecord placement,
        CancellationToken cancellationToken = default);
}
