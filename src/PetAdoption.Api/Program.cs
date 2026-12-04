using PetAdoption.Api.Applications;
using PetAdoption.Api.Placement;
using PetAdoption.Core.Applications;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<IApplicationStore>(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var environment = services.GetRequiredService<IHostEnvironment>();
    var path = configuration["ApplicationStorage:Path"] ?? "App_Data/applications.db";
    return new SqliteApplicationStore(Path.GetFullPath(path, environment.ContentRootPath));
});
builder.Services.AddPlacementApi();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

// Liveness check used to confirm the API is running.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("GetHealth");

app.MapGet("/", () => Results.Redirect("/Placements/Finalize"));

app.MapPlacementEndpoints();
app.MapRazorPages();

app.Run();

public partial class Program;
