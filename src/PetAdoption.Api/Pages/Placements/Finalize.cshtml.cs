using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Authorization;
using PetAdoption.Core.Decisions;
using PetAdoption.Core.Placement;

namespace PetAdoption.Api.Pages.Placements;

public class FinalizeModel(
    PlacementFinalizationService placementService,
    ApplicationDecisionService decisionService,
    IApplicationStore applications,
    TimeProvider timeProvider) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? SuccessMessage { get; private set; }

    public string? ErrorMessage { get; private set; }

    public string? ResultStatus { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid
            || Input.AnimalId == Guid.Empty
            || Input.ApplicationId == Guid.Empty)
        {
            ErrorMessage = "Animal ID and Application ID must be non-empty GUIDs.";
            ResultStatus = "error";
            return Page();
        }

        try
        {
            if (Input.SeedApproval)
            {
                var actor = User.IsInRole(nameof(Role.Admin)) ? Role.Admin : Role.Staff;
                if (applications.Get(Input.ApplicationId) is not null
                    && !User.IsInRole(nameof(Role.Staff)) && !User.IsInRole(nameof(Role.Admin)))
                {
                    return Forbid();
                }

                decisionService.Approve(
                    Input.ApplicationId.ToString(),
                    actor,
                    string.IsNullOrWhiteSpace(Input.ApprovalReason)
                        ? "Approved via finalize page"
                        : Input.ApprovalReason.Trim());
            }

            var placement = await placementService.FinalizeAsync(
                Input.AnimalId,
                Input.ApplicationId,
                timeProvider.GetUtcNow(),
                cancellationToken);

            SuccessMessage =
                $"Placement confirmed for animal {placement.AnimalId}.";
            ResultStatus = placement.Status.ToString();
            return Page();
        }
        catch (InvalidApplicationStatusTransitionException exception)
        {
            ErrorMessage = exception.Message;
            ResultStatus = "error";
            return Page();
        }
        catch (IneligiblePlacementApplicationException exception)
        {
            ErrorMessage = exception.Reason switch
            {
                PlacementBlockReason.ReviewMissing =>
                    "The pre-placement review is missing or incomplete. Staff must record it on the Application status page before finalization.",
                PlacementBlockReason.ReviewNotCleared =>
                    "The pre-placement review outcome is Not Cleared. Only a Cleared review allows finalization.",
                _ => "Application is not eligible. It must be Approved before finalization."
            };
            ResultStatus = "error";
            return Page();
        }
        catch (DuplicateConfirmedPlacementException)
        {
            ErrorMessage =
                "This animal already has a confirmed placement.";
            ResultStatus = "error";
            return Page();
        }
        catch (InvalidPlacementTransitionException exception)
        {
            ErrorMessage = exception.Message;
            ResultStatus = "error";
            return Page();
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = exception.Message;
            ResultStatus = "error";
            return Page();
        }
    }

    public sealed class InputModel
    {
        [Required]
        public Guid AnimalId { get; set; }

        [Required]
        public Guid ApplicationId { get; set; }

        public bool SeedApproval { get; set; }

        public string? ApprovalReason { get; set; }
    }
}
