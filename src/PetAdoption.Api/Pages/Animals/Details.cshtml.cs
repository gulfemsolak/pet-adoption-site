using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Animals;

namespace PetAdoption.Api.Pages.Animals;

public sealed class DetailsModel(AnimalService animals) : PageModel
{
    public Animal? Animal { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            Animal = await animals.GetAsync(id, cancellationToken);
        }
        catch (AnimalNotFoundException)
        {
            // Friendly not-found page rendered inside the shared layout.
            Response.StatusCode = StatusCodes.Status404NotFound;
        }

        return Page();
    }
}
