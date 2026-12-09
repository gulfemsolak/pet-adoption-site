using System.ComponentModel.DataAnnotations;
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
    public InputModel Input { get; set; } = new();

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
            foreach (var (field, message) in exception.Errors)
            {
                ModelState.AddModelError($"{nameof(Input)}.{field}", message);
            }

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
