using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Animals;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Api.Pages.Animals;

[Authorize(Roles = nameof(Role.Staff) + "," + nameof(Role.Admin))]
public sealed class EditModel(AnimalService animals) : PageModel
{
    [BindProperty]
    public AnimalFormInput Input { get; set; } = new();

    public bool IsNotFound { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            Input = AnimalFormInput.From(await animals.GetAsync(id, cancellationToken));
            return Page();
        }
        catch (AnimalNotFoundException)
        {
            return AnimalNotFound();
        }
    }

    public async Task<IActionResult> OnPostAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            // UpdateAsync keeps the animal's current status.
            await animals.UpdateAsync(
                id,
                Input.Name!,
                Input.Species!,
                Input.AgeInYears!.Value,
                Input.Description,
                cancellationToken);
            return RedirectToPage("./Details", new { id });
        }
        catch (AnimalValidationException exception)
        {
            ModelState.AddAnimalErrors(exception, nameof(Input));
            return Page();
        }
        catch (AnimalNotFoundException)
        {
            return AnimalNotFound();
        }
    }

    private PageResult AnimalNotFound()
    {
        IsNotFound = true;
        Response.StatusCode = StatusCodes.Status404NotFound;
        return Page();
    }
}
