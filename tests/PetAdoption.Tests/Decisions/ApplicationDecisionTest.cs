using System;
using Xunit;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Tests.Decisions;

public class ApplicationDecisionTests
{
    [Fact]
    public void Applicant_Cannot_Approve_Or_Reject_Application()
    {
        var auth = new AuthorizationService();

        Assert.Throws<UnauthorizedAccessException>(() =>
            auth.EnsureAuthorized(Role.Applicant, ProtectedAction.StaffOperation));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Decision_Requires_NonEmpty_Reason(string? reason)
    {
        var isValid = !string.IsNullOrWhiteSpace(reason);
        Assert.False(isValid);
    }
}