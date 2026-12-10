using PetAdoption.Core.Animals;

namespace PetAdoption.Api.Animals;

public static class AnimalServiceCollectionExtensions
{
    public static IServiceCollection AddAnimalApi(
        this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddSingleton<IAnimalRepository, InMemoryAnimalRepository>();
        services.AddSingleton<AnimalService>();
        services.AddSingleton<IAnimalAdoptionRecorder>(
            provider => provider.GetRequiredService<AnimalService>());

        return services;
    }
}
