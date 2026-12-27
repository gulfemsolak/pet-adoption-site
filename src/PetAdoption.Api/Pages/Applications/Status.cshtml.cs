using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Api.Applications;
using PetAdoption.Core;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Authorization;
using PetAdoption.Core.Decisions;
using PetAdoption.Core.Placement;

namespace PetAdoption.Api.Pages.Applications;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class StatusModel(
    IApplicationStore store,
    ApplicationWorkflow workflow,
    ApplicationDecisionService decisions,
    PrePlacementReviewService reviews,
    IPrePlacementReviewStore reviewStore,
    ApplicationReceiptAccess receiptAccess,
    ApplicationHistoryService history,
    TimeProvider timeProvider) : PageModel
{
    public AdoptionApplication Application { get; private set; } = null!;
    public string? ErrorMessage { get; private set; }

    [BindProperty]
    [StringLength(1000, ErrorMessage = "Use 1,000 characters or fewer for the decision reason.")]
    public string? DecisionReason { get; set; }

    [BindProperty]
    public PrePlacementReviewOutcome? ReviewOutcome { get; set; }

    [BindProperty]
    [StringLength(1000, ErrorMessage = "Use 1,000 characters or fewer for the review reason.")]
    public string? ReviewReason { get; set; }

    private Role? StaffRole => User.IsInRole(nameof(Role.Admin)) ? Role.Admin
        : User.IsInRole(nameof(Role.Staff)) ? Role.Staff : null;

    public bool CanStartReview => StaffRole.HasValue
        && ApplicationStatus.CanTransition(Application.Status, ApplicationStatus.UnderReview);

    public bool CanDecide => StaffRole.HasValue
        && ApplicationStatus.CanTransition(Application.Status, ApplicationStatus.Approved);

    public bool CanRecordReview => StaffRole.HasValue
        && Application.Status == ApplicationStatus.Approved;

    /// <summary>The latest pre-placement review; shown to staff only.</summary>
    public PrePlacementReviewRecord? Review => StaffRole.HasValue
        ? reviewStore.GetLatest(Application.Id)
        : null;

    public static string Display(PrePlacementReviewOutcome outcome) =>
        outcome == PrePlacementReviewOutcome.NotCleared ? "Not Cleared" : outcome.ToString();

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
        RunStaffAction(id, ApplicationStatus.UnderReview, _ => workflow.Transition(Application, ApplicationStatus.UnderReview), DecisionReason);

    public IActionResult OnPostApprove(Guid id) =>
        RunStaffAction(id, ApplicationStatus.Approved, role => decisions.Approve(id.ToString("D"), role, DecisionReason ?? ""), DecisionReason);

    public IActionResult OnPostReject(Guid id) =>
        RunStaffAction(id, ApplicationStatus.Rejected, role => decisions.Reject(id.ToString("D"), role, DecisionReason ?? ""), DecisionReason);

    public IActionResult OnPostRecordReview(Guid id)
    {
        if (!StaffRole.HasValue || store.Get(id) is not { } application)
        {
            return NotFound();
        }

        if (application.Status != ApplicationStatus.Approved)
        {
            Application = application;
            ErrorMessage = "Only an Approved application can have a pre-placement review.";
            Response.StatusCode = StatusCodes.Status409Conflict;
            return Page();
        }

        if (ReviewOutcome is null)
        {
            ModelState.AddModelError(nameof(ReviewOutcome), "A review outcome is required.");
        }

        if (string.IsNullOrWhiteSpace(ReviewReason))
        {
            ModelState.AddModelError(nameof(ReviewReason), "A review reason is required.");
        }

        return RunStaffAction(
            id,
            $"Pre-placement review: {Display(ReviewOutcome.GetValueOrDefault())}",
            role => reviews.Record(id, role, ReviewOutcome, ReviewReason),
            ReviewReason);
    }

    public IActionResult OnPostWithdraw(Guid id)
    {
        if (!receiptAccess.Owns(HttpContext, id))
        {
            return NotFound();
        }

        return ChangeStatus(id, () => workflow.Transition(Application, ApplicationStatus.Withdrawn));
    }

    private IActionResult RunStaffAction(Guid id, string decision, Action<Role> action, string? reason)
    {
        if (StaffRole is not { } role)
        {
            return NotFound();
        }

        // DEF-007: a successful staff action is written to Application History. The access-code
        // sign-in has no user name, so the role is shown as the actor.
        var actor = string.IsNullOrWhiteSpace(User.Identity?.Name) ? role.ToString() : User.Identity.Name;
        return ChangeStatus(id, () => action(role), () => history.RecordDecision(
            id.ToString("D"), actor, role.ToString(), decision, reason, timeProvider.GetUtcNow()));
    }

    private IActionResult ChangeStatus(Guid id, Action change, Action? afterChange = null)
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
            afterChange?.Invoke();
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
