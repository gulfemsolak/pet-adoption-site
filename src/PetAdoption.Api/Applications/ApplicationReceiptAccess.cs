using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;

namespace PetAdoption.Api.Applications;

public sealed class ApplicationReceiptAccess(IDataProtectionProvider protection, IWebHostEnvironment environment)
{
    private const string CookieName = "PetAdoption.Receipt";
    private readonly IDataProtector protector = protection.CreateProtector("ApplicationReceiptAccess.v1");

    public void Grant(HttpContext context, Guid applicationId)
    {
        var receipt = protector.Protect(applicationId.ToString("D"));
        GrantForPage("Confirmation");
        GrantForPage("Status");

        void GrantForPage(string page)
        {
            context.Response.Cookies.Append(CookieName, receipt, new CookieOptions
            {
                Path = $"{context.Request.PathBase}/Applications/{page}/{applicationId:D}",
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Secure = context.Request.IsHttps || !environment.IsDevelopment()
            });
        }
    }

    public bool Owns(HttpContext context, Guid applicationId)
    {
        if (!context.Request.Cookies.TryGetValue(CookieName, out var receipt))
        {
            return false;
        }

        try
        {
            return protector.Unprotect(receipt) == applicationId.ToString("D");
        }
        catch (CryptographicException)
        {
            return false;
        }
    }
}
