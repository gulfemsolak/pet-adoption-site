using PetAdoption.Core.Applications;
using PetAdoption.Core.Decisions;

namespace PetAdoption.Api.Applications;

internal sealed class ApplicationDecisionStatusStore(
    InMemoryApplicationDecisionStore decisions,
    IApplicationStore applications,
    ApplicationWorkflow workflow) : IApplicationDecisionStore
{
    public void Save(DecisionRecord decision)
    {
        if (Guid.TryParse(decision.ApplicationId, out var id) && applications.Get(id) is { } application)
        {
            var status = decision.Outcome switch
            {
                DecisionOutcome.Approved => ApplicationStatus.Approved,
                DecisionOutcome.Rejected => ApplicationStatus.Rejected,
                _ => throw new ArgumentOutOfRangeException(nameof(decision))
            };
            workflow.Transition(application, status);
        }

        decisions.Save(decision);
    }

    public DecisionRecord? GetLatest(string applicationId) => decisions.GetLatest(applicationId);
}
