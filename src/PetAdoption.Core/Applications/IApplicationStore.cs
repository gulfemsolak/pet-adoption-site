namespace PetAdoption.Core.Applications;

public interface IApplicationStore
{
    IReadOnlyCollection<AdoptionApplication> Applications { get; }

    void Add(AdoptionApplication application);
}
