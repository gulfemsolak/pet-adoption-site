using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Api.Applications;
using PetAdoption.Core.Applications;

namespace PetAdoption.Api.Pages.Applications;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ConfirmationModel(IApplicationStore store, ApplicationReceiptAccess receiptAccess) : PageModel
{
    public Guid ApplicationReference { get; private set; }

    public IActionResult OnGet(Guid id)
    {
        if (!receiptAccess.Owns(HttpContext, id) || store.Get(id) is null)
        {
            return NotFound();
        }

        ApplicationReference = id;
        return Page();
    }
}
