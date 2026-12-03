using System.Collections.Concurrent;

namespace PetAdoption.Core.Applications;

public sealed class InMemoryApplicationStore
{
    private readonly ConcurrentQueue<AdoptionApplication> applications = new();

    public IReadOnlyCollection<AdoptionApplication> Applications => applications.ToArray();

    public void Add(AdoptionApplication application) => applications.Enqueue(application);
}
