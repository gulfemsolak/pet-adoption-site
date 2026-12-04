namespace PetAdoption.Core.Applications;

public interface IApplicationStore
{
    IReadOnlyCollection<AdoptionApplication> Applications { get; }

    /// <summary>
    /// Inserts an application and returns true. Returns false if inserting it
    /// would create a second active application for the same applicant and animal.
    /// </summary>
    bool TryAdd(AdoptionApplication application);
}
