using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Animals;

namespace PetAdoption.Api.Pages.Animals;

public sealed class IndexModel(AnimalService animals) : PageModel
{
    public IReadOnlyList<Animal> Animals { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        Animals = await animals.ListAsync(cancellationToken: cancellationToken);
}
