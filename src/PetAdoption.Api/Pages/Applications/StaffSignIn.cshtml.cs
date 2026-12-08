using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Api.Pages.Applications;

public sealed class StaffSignInModel(IConfiguration configuration) : PageModel
{
    [BindProperty]
    public string? AccessCode { get; set; }

    private string? ConfiguredCode => configuration["ApplicationReview:AccessCode"]
        ?? configuration["ApplicationReview:LocalAccessCode"];

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ConfiguredCode);

    public async Task<IActionResult> OnPostAsync()
    {
        var expected = ConfiguredCode;
        if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrEmpty(AccessCode)
            || !CryptographicOperations.FixedTimeEquals(Hash(expected), Hash(AccessCode)))
        {
            ModelState.AddModelError(nameof(AccessCode), "Staff sign-in is unavailable or the access code is incorrect.");
            return Page();
        }

        var staff = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, nameof(Role.Staff))], CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(staff);
        return RedirectToPage("./Review");
    }

    private static byte[] Hash(string value) => SHA256.HashData(Encoding.UTF8.GetBytes(value));
}
