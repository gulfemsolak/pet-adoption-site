using System.Collections.Concurrent;

namespace PetAdoption.Core.Decisions;

public sealed class InMemoryApplicationDecisionStore : IApplicationDecisionStore
{
    private readonly ConcurrentDictionary<string, DecisionRecord> _byApplication =
        new(StringComparer.Ordinal);

    public void Save(DecisionRecord decision)
    {
        ArgumentNullException.ThrowIfNull(decision);

        var key = Normalize(decision.ApplicationId);
        _byApplication.AddOrUpdate(
            key,
            decision,
            (_, existing) =>
                decision.DecidedAtUtc >= existing.DecidedAtUtc
                    ? decision
                    : existing);
    }

    public DecisionRecord? GetLatest(string applicationId)
    {
        if (string.IsNullOrWhiteSpace(applicationId))
        {
            return null;
        }

        return _byApplication.TryGetValue(Normalize(applicationId), out var decision)
            ? decision
            : null;
    }

    private static string Normalize(string applicationId) =>
        applicationId.Trim().ToLowerInvariant();
}
