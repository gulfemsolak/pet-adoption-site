using System.ComponentModel.DataAnnotations;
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
    public InputModel Input { get; set; } = new();

    public bool NotFoundAnimal { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var animal = await animals.GetAsync(id, cancellationToken);
            Input = new InputModel
            {
                Name = animal.Name,
                Species = animal.Species,
                AgeInYears = animal.AgeInYears,
                Description = animal.Description
            };
        }
        catch (AnimalNotFoundException)
        {
            NotFoundAnimal = true;
            Response.StatusCode = StatusCodes.Status404NotFound;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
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
            foreach (var (field, message) in exception.Errors)
            {
                ModelState.AddModelError($"{nameof(Input)}.{field}", message);
            }

            return Page();
        }
        catch (AnimalNotFoundException)
        {
            NotFoundAnimal = true;
            Response.StatusCode = StatusCodes.Status404NotFound;
            return Page();
        }
    }

    public sealed class InputModel
    {
        public string? Name { get; set; }

        public string? Species { get; set; }

        [Required(ErrorMessage = "Age is required.")]
        public int? AgeInYears { get; set; }

        public string? Description { get; set; }
    }
}
