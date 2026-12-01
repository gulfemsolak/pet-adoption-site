using Microsoft.Extensions.DependencyInjection.Extensions;
using PetAdoption.Core.Placement;

namespace PetAdoption.Api.Placement;

public static class PlacementServiceCollectionExtensions
{
    public static IServiceCollection AddPlacementApi(
        this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddSingleton<IPlacementRepository, InMemoryPlacementRepository>();
        services.TryAddSingleton<
            IPlacementEligibilityPolicy,
            UnconfiguredPlacementEligibilityPolicy>();
        services.AddScoped<PlacementFinalizationService>();
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
