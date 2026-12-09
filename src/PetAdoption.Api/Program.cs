using Microsoft.AspNetCore.Authentication.Cookies;
using PetAdoption.Api.Animals;
using PetAdoption.Api.Applications;
using PetAdoption.Api.Placement;
using PetAdoption.Core.Animals;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Decisions;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("App_Data/application-review.local.json", optional: true);
}

builder.Services.AddRazorPages();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Applications/StaffSignIn";
        options.Cookie.Name = "PetAdoption.Staff";
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = false;
    });
builder.Services.AddAuthorization();
builder.Services.AddSingleton<ApplicationReceiptAccess>();
builder.Services.AddSingleton<ApplicationWorkflow>();
builder.Services.AddSingleton<IApplicationStore>(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var environment = services.GetRequiredService<IHostEnvironment>();
    var path = configuration["ApplicationStorage:Path"] ?? "App_Data/applications.db";
    return new SqliteApplicationStore(Path.GetFullPath(path, environment.ContentRootPath));
});
builder.Services.AddAnimalApi();
builder.Services.AddPlacementApi();
builder.Services.AddSingleton<InMemoryApplicationDecisionStore>();
builder.Services.AddSingleton<IApplicationDecisionStore, ApplicationDecisionStatusStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment()
    && app.Configuration.GetValue("Animals:SeedFakeData", defaultValue: true))
{
    await AnimalSeedData.SeedAsync(app.Services.GetRequiredService<AnimalService>());
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

// Liveness check used to confirm the API is running.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("GetHealth");

app.MapGet("/", () => Results.Redirect("/Placements/Finalize"));

app.MapAnimalEndpoints();
app.MapPlacementEndpoints();
app.MapRazorPages();

app.Run();

public partial class Program;
