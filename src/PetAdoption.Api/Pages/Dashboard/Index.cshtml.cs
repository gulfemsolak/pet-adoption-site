using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Animals;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Api.Pages.Dashboard;

[Authorize(Roles = nameof(Role.Staff) + "," + nameof(Role.Admin))]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class IndexModel(IApplicationStore applicationStore, AnimalService animalService) : PageModel
{
    public IReadOnlyList<AdoptionApplication> PendingApplications { get; private set; } = [];
    public int AvailableCount { get; private set; }
    public int OnHoldCount { get; private set; }
    public int AdoptedCount { get; private set; }
    public int WithdrawnCount { get; private set; }
    public int TotalAnimalsCount { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        PendingApplications = applicationStore.Applications
            .Where(a => string.Equals(a.Status, ApplicationStatus.Submitted, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(a => a.SubmittedAt)
            .ToArray();

        var animals = await animalService.ListAsync(cancellationToken: cancellationToken);
        TotalAnimalsCount = animals.Count;
        AvailableCount = animals.Count(a => a.Status == AnimalStatus.Available);
        OnHoldCount = animals.Count(a => a.Status == AnimalStatus.OnHold);
        AdoptedCount = animals.Count(a => a.Status == AnimalStatus.Adopted);
        WithdrawnCount = animals.Count(a => a.Status == AnimalStatus.Withdrawn);
    }
}
