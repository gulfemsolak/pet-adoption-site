using System;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Core.Decisions;

public class ApplicationDecisionService
{
    private readonly AuthorizationService _authorizationService;

    public ApplicationDecisionService(AuthorizationService authorizationService)
    {
        _authorizationService = authorizationService ?? throw new ArgumentNullException(nameof(authorizationService));
    }

    public DecisionRecord Approve(string applicationId, Role actorRole, string reason)
    {
        return Decide(applicationId, actorRole, reason, DecisionOutcome.Approved);
    }

    public DecisionRecord Reject(string applicationId, Role actorRole, string reason)
    {
        return Decide(applicationId, actorRole, reason, DecisionOutcome.Rejected);
    }

    private DecisionRecord Decide(string applicationId, Role actorRole, string reason, DecisionOutcome outcome)
    {
        _authorizationService.EnsureAuthorized(actorRole, ProtectedAction.StaffOperation);

        if (string.IsNullOrWhiteSpace(applicationId))
        {
            throw new ArgumentException("Application ID is required.", nameof(applicationId));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("A decision reason is required.", nameof(reason));
        }

        return new DecisionRecord(
            ApplicationId: applicationId.Trim(),
            Outcome: outcome,
            DecidedByRole: actorRole,
            Reason: reason.Trim(),
            DecidedAtUtc: DateTimeOffset.UtcNow
        );
    }
}