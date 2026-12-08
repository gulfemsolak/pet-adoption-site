namespace PetAdoption.Core.Applications;

public static class ApplicationStatus
{
    public const string Submitted = "Submitted";
    public const string UnderReview = "Under Review";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
    public const string Withdrawn = "Withdrawn";

    public static bool CanTransition(string current, string target) => (current, target) switch
    {
        (Submitted, UnderReview or Withdrawn) => true,
        (UnderReview, Approved or Rejected or Withdrawn) => true,
        _ => false
    };
}
