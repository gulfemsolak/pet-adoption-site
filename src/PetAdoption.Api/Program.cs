using Microsoft.AspNetCore.Authentication.Cookies;
using PetAdoption.Api.Animals;
using PetAdoption.Api.Applications;
using PetAdoption.Api.Operations;
using PetAdoption.Api.Placement;
using PetAdoption.Api.Seed;
using PetAdoption.Core.Applications;
using PetAdoption.Core.Decisions;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("App_Data/application-review.local.json", optional: true);
}

builder.Services.AddRazorPages();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<UnhandledExceptionHandler>();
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
builder.Services.AddSingleton<PetAdoption.Core.ApplicationHistoryService>();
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
builder.Services.AddFakeDataSeeder();

var app = builder.Build();
await app.SeedFakeDataInDevelopmentAsync();

// Method, path, status, duration and trace id only - never bodies, query strings or headers.
app.UseMiddleware<RequestLoggingMiddleware>();
if (!app.Environment.IsDevelopment())
{
    // Unhandled errors -> logged with trace id, answered with ProblemDetails.
    app.UseExceptionHandler();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

// Liveness check: {"status":"ok","version":"<APP_VERSION>"}.
app.MapHealthEndpoint();

app.MapGet("/", () => Results.Redirect("/Animals"));

app.MapAnimalEndpoints();
app.MapPlacementEndpoints();
app.MapRazorPages();

app.Run();

public partial class Program;
