using System;
using Xunit;
using PetAdoption.Core.Authorization; // Kendi namespace yapına göre uyarlayabilirsin

namespace PetAdoption.Tests.Authorization;

public class AuthorizationTests
{
    [Fact]
    public void Applicant_Cannot_Access_StaffOnly_Operation()
    {
        var auth = new AuthorizationService();

        Assert.Throws<UnauthorizedAccessException>(() =>
            auth.EnsureAuthorized(Role.Applicant, ProtectedAction.StaffOperation));
    }

    [Theory]
    [InlineData(Role.Staff)]
    [InlineData(Role.Admin)]
    public void Staff_And_Admin_Can_Access_StaffOnly_Operation(Role allowedRole)
    {
        var auth = new AuthorizationService();

        var exception = Record.Exception(() =>
            auth.EnsureAuthorized(allowedRole, ProtectedAction.StaffOperation));

        Assert.Null(exception);
    }

    [Fact]
    public void Applicant_Can_Access_ApplicantOperation()
    {
        var auth = new AuthorizationService();

        var exception = Record.Exception(() =>
            auth.EnsureAuthorized(Role.Applicant, ProtectedAction.ApplicantOperation));

        Assert.Null(exception);
    }

    [Fact]
    public void Unknown_Or_Invalid_Role_Is_Rejected()
    {
        var auth = new AuthorizationService();
        var invalidRole = (Role)999;

        Assert.Throws<UnauthorizedAccessException>(() =>
            auth.EnsureAuthorized(invalidRole, ProtectedAction.StaffOperation));
    }
}