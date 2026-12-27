using Microsoft.Extensions.DependencyInjection.Extensions;
using PetAdoption.Core.Authorization;
using PetAdoption.Core.Decisions;
using PetAdoption.Core.Placement;

namespace PetAdoption.Api.Placement;

public static class PlacementServiceCollectionExtensions
{
    public static IServiceCollection AddPlacementApi(
        this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddSingleton<IPlacementRepository, InMemoryPlacementRepository>();
        services.AddSingleton<IApplicationDecisionStore, InMemoryApplicationDecisionStore>();
        services.AddSingleton<AuthorizationService>();
        services.AddSingleton<ApplicationDecisionService>();
        services.AddSingleton<IPrePlacementReviewStore, InMemoryPrePlacementReviewStore>();
        services.AddSingleton<PrePlacementReviewService>();
        services.TryAddSingleton<
            IPlacementEligibilityPolicy,
            ApprovedApplicationEligibilityPolicy>();
        services.AddScoped<PlacementFinalizationService>();
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}

