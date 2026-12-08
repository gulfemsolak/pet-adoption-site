using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetAdoption.Api.Applications;
using PetAdoption.Core.Applications;

namespace PetAdoption.Api.Pages.Applications;

public class SubmitModel(IApplicationStore store, TimeProvider timeProvider, ApplicationReceiptAccess receiptAccess)
    : PageModel
{
    // The application form uses sample animals until the shared animal catalog is available.
    private static readonly DemoAnimal[] Animals =
    [
        new(Guid.Parse("baf598c3-705b-4019-b5cd-aee6b051a283"), "Miso (cat)", true),
        new(Guid.Parse("df11638d-c993-4c87-baae-3ed249df6d06"), "Poppy (dog)", true),
        new(Guid.Parse("aa79d809-bdec-464a-b777-eeccf08b9ee4"), "Luna (dog)", false)
    ];

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [TempData]
    public Guid? ApplicationReference { get; set; }

    public IEnumerable<SelectListItem> AvailableAnimals => Animals
        .Where(animal => animal.IsAvailable)
        .Select(animal => new SelectListItem(animal.Name, animal.Id.ToString()));

    public IActionResult OnPost()
    {
        var animalId = Guid.Empty;
        if (!string.IsNullOrWhiteSpace(Input.AnimalId)
            && (!Guid.TryParse(Input.AnimalId, out animalId)
                || !Animals.Any(animal => animal.Id == animalId && animal.IsAvailable)))
        {
            ModelState.AddModelError(
                $"{nameof(Input)}.{nameof(InputModel.AnimalId)}",
                "Select an animal currently available for adoption.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var application = new AdoptionApplication(
            Guid.NewGuid(),
            animalId,
            Input.ContactEmail!,
            Input.Reason!,
            timeProvider.GetUtcNow());

        if (!store.TryAdd(application))
        {
            ModelState.AddModelError(
                $"{nameof(Input)}.{nameof(InputModel.ContactEmail)}",
                "You already have an active application for this animal.");
            return Page();
        }

        receiptAccess.Grant(HttpContext, application.Id);
        ApplicationReference = application.Id;
        return RedirectToPage("./Submit");
    }

    private sealed record DemoAnimal(Guid Id, string Name, bool IsAvailable);

    public sealed class InputModel
    {
        private string? contactEmail;
        private string? reason;

        [Required(ErrorMessage = "Select an animal.")]
        public string? AnimalId { get; set; }

        [Required(ErrorMessage = "Enter your email address.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(254, ErrorMessage = "Use 254 characters or fewer for the email address.")]
        public string? ContactEmail
        {
            get => contactEmail;
            set => contactEmail = value?.Trim();
        }

        [Required(ErrorMessage = "Enter a reason for adopting.")]
        [StringLength(1000, ErrorMessage = "Use 1,000 characters or fewer for the reason.")]
        public string? Reason
        {
            get => reason;
            set => reason = value?.Trim();
        }
    }
}
