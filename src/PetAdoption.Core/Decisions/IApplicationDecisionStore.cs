namespace PetAdoption.Core.Decisions;

public interface IApplicationDecisionStore
{
    void Save(DecisionRecord decision);

    DecisionRecord? GetLatest(string applicationId);
}
