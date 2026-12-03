using PetAdoption.Api.Placement;
using PetAdoption.Core.Applications;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<InMemoryApplicationStore>();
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
