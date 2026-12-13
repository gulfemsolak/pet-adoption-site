namespace PetAdoption.Api.Operations;

/// <summary>
/// Liveness check used by Docker, the deploy script and the smoke test
/// (PET-7 / OPS-02). The version is the APP_VERSION the image was built
/// with (the commit SHA in CI), so a deployment can be tied to a commit.
/// </summary>
public static class HealthEndpoint
{
    public const string VersionSettingKey = "APP_VERSION";

    public const string DefaultVersion = "dev";

    public static IEndpointRouteBuilder MapHealthEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health", (IConfiguration configuration) => Results.Ok(new
            {
                status = "ok",
                version = GetVersion(configuration)
            }))
            .WithName("GetHealth");
        return endpoints;
    }

    public static string GetVersion(IConfiguration configuration)
    {
        var version = configuration[VersionSettingKey];
        return string.IsNullOrWhiteSpace(version) ? DefaultVersion : version;
    }
}
