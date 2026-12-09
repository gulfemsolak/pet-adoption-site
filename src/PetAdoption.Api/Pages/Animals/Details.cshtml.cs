using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Animals;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Api.Pages.Animals;

public sealed class DetailsModel(AnimalService animals) : PageModel
{
    public Animal? Animal { get; private set; }

    public bool IsStaff =>
        User.IsInRole(nameof(Role.Staff)) || User.IsInRole(nameof(Role.Admin));

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            Animal = await animals.GetAsync(id, cancellationToken);
        }
        catch (AnimalNotFoundException)
        {
            // Friendly not-found page rendered with the shared layout.
            Response.StatusCode = StatusCodes.Status404NotFound;
        }

        return Page();
    }
}
