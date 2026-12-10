using System.Security.Claims;
using PetAdoption.Core.Animals;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Api.Pages.Animals;

/// <summary>
/// How animal statuses and staff-only links are shown on the animal pages.
/// </summary>
public static class AnimalStatusDisplay
{
    public static string Label(AnimalStatus status) => status switch
    {
        AnimalStatus.OnHold => "On Hold",
        _ => status.ToString()
    };

    /// <summary>Maps a status onto the shared <c>.status-badge</c> colours.</summary>
    public static string CssClass(AnimalStatus status) => status switch
    {
        AnimalStatus.Available => "confirmed",
        AnimalStatus.OnHold => "pending",
        AnimalStatus.Adopted => "adopted",
        AnimalStatus.Withdrawn => "rejected",
        _ => "error"
    };

    public static bool IsStaff(this ClaimsPrincipal user) =>
        user.IsInRole(nameof(Role.Staff)) || user.IsInRole(nameof(Role.Admin));
}
