using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Api.Pages.Applications;

[Authorize(Roles = nameof(Role.Staff) + "," + nameof(Role.Admin))]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ReviewModel(IApplicationStore store) : PageModel
{
    public IReadOnlyCollection<AdoptionApplication> Applications { get; private set; } = [];

    public void OnGet() => Applications = store.Applications.OrderByDescending(x => x.SubmittedAt).ToArray();

    public async Task<IActionResult> OnPostSignOutAsync()
    {
        await HttpContext.SignOutAsync();
        return RedirectToPage("./StaffSignIn");
    }
}
