using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Api.Applications;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Authorization;
using PetAdoption.Core.Decisions;

namespace PetAdoption.Api.Pages.Applications;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class StatusModel(
    IApplicationStore store,
    ApplicationWorkflow workflow,
    ApplicationDecisionService decisions,
    ApplicationReceiptAccess receiptAccess) : PageModel
{
    public AdoptionApplication Application { get; private set; } = null!;
    public string? ErrorMessage { get; private set; }

    [BindProperty]
    [StringLength(1000, ErrorMessage = "Use 1,000 characters or fewer for the decision reason.")]
    public string? DecisionReason { get; set; }

    private Role? StaffRole => User.IsInRole(nameof(Role.Admin)) ? Role.Admin
        : User.IsInRole(nameof(Role.Staff)) ? Role.Staff : null;

    public bool CanStartReview => StaffRole.HasValue
        && ApplicationStatus.CanTransition(Application.Status, ApplicationStatus.UnderReview);

    public bool CanDecide => StaffRole.HasValue
        && ApplicationStatus.CanTransition(Application.Status, ApplicationStatus.Approved);

    public bool CanWithdraw => receiptAccess.Owns(HttpContext, Application.Id)
        && ApplicationStatus.CanTransition(Application.Status, ApplicationStatus.Withdrawn);

    public IActionResult OnGet(Guid id)
    {
        if ((!StaffRole.HasValue && !receiptAccess.Owns(HttpContext, id)) || store.Get(id) is not { } application)
        {
            return NotFound();
        }

        Application = application;
        return Page();
    }

    public IActionResult OnPostStartReview(Guid id) =>
        RunStaffAction(id, _ => workflow.Transition(Application, ApplicationStatus.UnderReview));

    public IActionResult OnPostApprove(Guid id) =>
        RunStaffAction(id, role => decisions.Approve(id.ToString("D"), role, DecisionReason ?? ""));

    public IActionResult OnPostReject(Guid id) =>
        RunStaffAction(id, role => decisions.Reject(id.ToString("D"), role, DecisionReason ?? ""));

    public IActionResult OnPostWithdraw(Guid id)
    {
        if (!receiptAccess.Owns(HttpContext, id))
        {
            return NotFound();
        }

        return ChangeStatus(id, () => workflow.Transition(Application, ApplicationStatus.Withdrawn));
    }

    private IActionResult RunStaffAction(Guid id, Action<Role> action)
    {
        if (StaffRole is not { } role)
        {
            return NotFound();
        }

        return ChangeStatus(id, () => action(role));
    }

    private IActionResult ChangeStatus(Guid id, Action change)
    {
        if (store.Get(id) is not { } application)
        {
            return NotFound();
        }

        Application = application;
        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return Page();
        }

        try
        {
            change();
            return RedirectToPage("./Status", new { id });
        }
        catch (InvalidApplicationStatusTransitionException exception)
        {
            Application = store.Get(id) ?? application;
            ErrorMessage = exception.Message;
            Response.StatusCode = StatusCodes.Status409Conflict;
            return Page();
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(DecisionReason), exception.Message);
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return Page();
        }
    }
}
