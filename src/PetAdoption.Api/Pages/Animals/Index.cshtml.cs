using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Animals;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Api.Pages.Animals;

public sealed class IndexModel(AnimalService animals) : PageModel
{
    public IReadOnlyList<Animal> Animals { get; private set; } = [];

    public bool IsStaff =>
        User.IsInRole(nameof(Role.Staff)) || User.IsInRole(nameof(Role.Admin));

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        Animals = await animals.ListAsync(cancellationToken: cancellationToken);

    public static string StatusLabel(AnimalStatus status) => status switch
    {
        AnimalStatus.OnHold => "On Hold",
        _ => status.ToString()
    };

    public static string StatusCss(AnimalStatus status) => status switch
    {
        AnimalStatus.Available => "confirmed",
        AnimalStatus.OnHold => "pending",
        AnimalStatus.Adopted => "adopted",
        _ => "rejected"
    };
}
