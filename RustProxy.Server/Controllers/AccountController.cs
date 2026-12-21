using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using RustProxy.Server.Security;

namespace RustProxy.Server.Controllers;

/// <summary>Manages the administrator's browser session.</summary>
public sealed class AccountController(AdministratorAccess access) : Controller
{
    [HttpPost("/account/login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([FromForm] string? username, [FromForm] string? password, [FromForm] string? returnUrl = null)
    {
        var actor = access.Authenticate(username ?? string.Empty, password ?? string.Empty);
        if (actor is null)
        {
            return RedirectToPageLogin();
        }

        await HttpContext.SignInAsync(AdministratorAccess.SchemeName, actor);
        return LocalRedirect(ResolveReturnUrl(returnUrl));

        string ResolveReturnUrl(string? candidate)
        {
            if (string.IsNullOrWhiteSpace(candidate) || !Url.IsLocalUrl(candidate))
            {
                return "~/";
            }

            var path = candidate.Split('?', '#')[0].TrimEnd('/');
            if (string.Equals(path, "/login", StringComparison.OrdinalIgnoreCase))
            {
                return "~/";
            }

            return candidate;
        }

        IActionResult RedirectToPageLogin()
        {
            var query = QueryString.Create("failed", "true");
            if (Url.IsLocalUrl(returnUrl))
            {
                query = query.Add("ReturnUrl", returnUrl!);
            }

            return LocalRedirect("~/login" + query);
        }
    }

    [HttpPost("/logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AdministratorAccess.SchemeName);
        return LocalRedirect("~/");
    }
}