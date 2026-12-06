namespace PetAdoption.Domain.Audit;

public sealed record ApplicationHistoryEntry(
    string ApplicationId,
    string Actor,
    string Decision,
    string? Reason,
    DateTimeOffset Timestamp
);

public sealed class ApplicationHistoryService
{
    private readonly List<ApplicationHistoryEntry> _entries = [];

    public void RecordDecision(
        string applicationId,
        string actor,
        string actorRole,
        string decision,
        string? reason,
        DateTimeOffset timestamp)
    {
        EnsureAuthorizedRole(actorRole);

        if (string.IsNullOrWhiteSpace(applicationId))
            throw new ArgumentException("Application ID is required.", nameof(applicationId));

        if (string.IsNullOrWhiteSpace(actor))
            throw new ArgumentException("Actor is required.", nameof(actor));

        if (string.IsNullOrWhiteSpace(decision))
            throw new ArgumentException("Decision is required.", nameof(decision));

        string? normalizedReason = NormalizeOptionalText(reason);

        _entries.Add(new ApplicationHistoryEntry(
            applicationId.Trim(),
            actor.Trim(),
            decision.Trim(),
            normalizedReason,
            timestamp));
    }

    public IReadOnlyList<ApplicationHistoryEntry> GetHistory(string applicationId, string requesterRole)
    {
        EnsureAuthorizedRole(requesterRole);

        var normalizedApplicationId = applicationId.Trim();

        return _entries
            .Where(e => e.ApplicationId == normalizedApplicationId)
            .OrderBy(e => e.Timestamp)
            .ToList()
            .AsReadOnly();
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static void EnsureAuthorizedRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new UnauthorizedAccessException("Role is required.");

        string normalizedRole = role.Trim();
        bool isStaffOrAdmin =
            normalizedRole.Equals("Staff", StringComparison.OrdinalIgnoreCase) ||
            normalizedRole.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        if (!isStaffOrAdmin)
        {
            throw new UnauthorizedAccessException("Only authorized staff can access or record application history.");
        }
    }
}
