namespace PetAdoption.Core.Applications;

public interface IApplicationStore
{
    IReadOnlyCollection<AdoptionApplication> Applications { get; }

    /// <summary>
    /// Saves the application unless an active application already exists for the same applicant and animal.
    /// Returns true when a new record is saved.
    /// </summary>
    bool TryAdd(AdoptionApplication application);
}
