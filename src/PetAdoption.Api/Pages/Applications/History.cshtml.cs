using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Api.Pages.Applications;

[Authorize(Roles = nameof(Role.Staff) + "," + nameof(Role.Admin))]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class HistoryModel(
    IApplicationStore applicationStore,
    ApplicationHistoryService historyService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? ApplicationId { get; set; }

    public IReadOnlyList<AdoptionApplication> Applications { get; private set; } = [];
    public IReadOnlyList<ApplicationHistoryEntry> Entries { get; private set; } = [];

    public void OnGet()
    {
        Applications = applicationStore.Applications
            .OrderByDescending(a => a.SubmittedAt)
            .ToArray();

        string role = User.FindFirstValue(ClaimTypes.Role) ?? nameof(Role.Staff);

        if (!string.IsNullOrWhiteSpace(ApplicationId))
        {
            Entries = historyService.GetHistory(ApplicationId, role);
            return;
        }

        Entries = Applications
            .SelectMany(app => historyService.GetHistory(app.Id.ToString(), role))
            .OrderByDescending(e => e.Timestamp)
            .ToArray();
    }
}
