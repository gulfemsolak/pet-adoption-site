namespace PetAdoption.Core.Applications;

public interface IApplicationStore
{
    IReadOnlyCollection<AdoptionApplication> Applications { get; }

    AdoptionApplication? Get(Guid id);

    /// <summary>Updates the status only if the record still has the expected status.</summary>
    bool TryUpdateStatus(AdoptionApplication application, string target);

    /// <summary>
    /// Inserts an application and returns true. Returns false if inserting it
    /// would create a second active application for the same applicant and animal.
    /// </summary>
    bool TryAdd(AdoptionApplication application);
}
