using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Animals;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Api.Pages.Animals;

[Authorize(Roles = nameof(Role.Staff) + "," + nameof(Role.Admin))]
public sealed class CreateModel(AnimalService animals) : PageModel
{
    [BindProperty]
    public AnimalFormInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var animal = await animals.CreateAsync(
                Input.Name!,
                Input.Species!,
                Input.AgeInYears!.Value,
                Input.Description,
                cancellationToken);
            return RedirectToPage("./Details", new { id = animal.Id });
        }
        catch (AnimalValidationException exception)
        {
            ModelState.AddAnimalErrors(exception, nameof(Input));
            return Page();
        }
    }
}
