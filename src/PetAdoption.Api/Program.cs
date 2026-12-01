using PetAdoption.Api.Placement;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPlacementApi();

var app = builder.Build();

app.UseHttpsRedirection();

// Liveness check used to confirm the API is running.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("GetHealth");

app.MapPlacementEndpoints();

app.Run();

public partial class Program;
