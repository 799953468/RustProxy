using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using RustProxy.Server.Security;

namespace RustProxy.Server.Controllers;

/// <summary>Manages the administrator's browser session.</summary>
public sealed class AccountController(AdministratorAccess access) : Controller
{
    [HttpPost("/account/login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([FromForm] string? username, [FromForm] string? password)
    {
        if (!AdministratorAccess.AllowsLogin(HttpContext))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var actor = access.Authenticate(username ?? string.Empty, password ?? string.Empty);
        if (actor is null)
        {
            return LocalRedirect("~/login?failed=true");
        }

        await HttpContext.SignInAsync(AdministratorAccess.SchemeName, actor);
        return LocalRedirect("~/import");
    }

    [HttpPost("/logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AdministratorAccess.SchemeName);
        return LocalRedirect("~/");
    }
}