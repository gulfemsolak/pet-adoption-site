namespace PetAdoption.Core.Applications;

public sealed class ApplicationWorkflow(IApplicationStore store)
{
    public void Transition(AdoptionApplication application, string target)
    {
        if (!ApplicationStatus.CanTransition(application.Status, target))
        {
            throw new InvalidApplicationStatusTransitionException(application.Status, target);
        }

        if (!store.TryUpdateStatus(application, target))
        {
            var latest = store.Get(application.Id);
            throw new InvalidApplicationStatusTransitionException(
                latest?.Status ?? application.Status, target);
        }
    }
}
