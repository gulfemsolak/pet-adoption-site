using PetAdoption.Domain.Audit;
using Xunit;

namespace PetAdoption.Tests;

public sealed class ApplicationHistoryAuditTests
{
    [Fact]
    public void RecordDecision_ShouldStoreActorTimestampDecisionAndReason_ForStaff()
    {
        var service = new ApplicationHistoryService();
        var timestamp = new DateTimeOffset(2026, 12, 7, 14, 30, 0, TimeSpan.FromHours(3));

        service.RecordDecision(
            applicationId: "APP-101",
            actor: "staff_ayse",
            actorRole: "Staff",
            decision: "Approved",
            reason: "Home check passed",
            timestamp: timestamp);

        var history = service.GetHistory("APP-101", "Staff");

        Assert.Single(history);
        Assert.Equal("staff_ayse", history[0].Actor);
        Assert.Equal("Approved", history[0].Decision);
        Assert.Equal("Home check passed", history[0].Reason);
        Assert.Equal(timestamp, history[0].Timestamp);
    }

    [Fact]
    public void RecordDecision_AndGetHistory_ShouldThrowForApplicantRole()
    {
        var service = new ApplicationHistoryService();
        var timestamp = DateTimeOffset.UtcNow;

        Assert.Throws<UnauthorizedAccessException>(() =>
            service.RecordDecision("APP-101", "user_ali", "Applicant", "Approved", null, timestamp));

        Assert.Throws<UnauthorizedAccessException>(() =>
            service.GetHistory("APP-101", "Applicant"));
    }
}
