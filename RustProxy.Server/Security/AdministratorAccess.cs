using Microsoft.AspNetCore.Identity;
using SqlSugar;
using RustProxy.Server.Entities;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace RustProxy.Server.Security;

/// <summary>Issues process-local credential stamps and checks them against the stored password hash.</summary>
public sealed class AdministratorAccess(ISqlSugarClient database)
{
    public const string SchemeName = "Administrator";

    internal static bool AllowsLogin(HttpContext context)
    {
        return context.Request.IsHttps || (context.Connection.RemoteIpAddress is { } address && System.Net.IPAddress.IsLoopback(address));
    }

    private const string StampClaim = "rustproxy:administrator-credential";
    private readonly byte[] _stampKey = RandomNumberGenerator.GetBytes(32);

    private readonly PasswordHasher<AdministratorAccount> _hasher = new();

    /// <summary>Seeds the account when the server initializes its metadata database.</summary>
    public void Initialize()
    {
        database.CodeFirst.InitTables<AdministratorAccount>();
        if (FindAdministrator() is null)
        {
            var account = new AdministratorAccount { UserName = "admin" };
            account.PasswordHash = _hasher.HashPassword(account, "admin");
            database.Insertable(account).ExecuteCommand();
        }
    }

    private AdministratorAccount? FindAdministrator()
    {
        return database.Queryable<AdministratorAccount>().First(account => account.UserName == "admin");
    }

    /// <summary>Verifies the password against the stored administrator credentials.</summary>
    public ClaimsPrincipal? Authenticate(string userName, string password)
    {
        var account = FindAdministrator();
        if (account is null || userName != account.UserName ||
            _hasher.VerifyHashedPassword(account, account.PasswordHash, password) == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.Name, "admin"), new Claim(ClaimTypes.Role, "Administrator"), new Claim(StampClaim, Stamp(account.PasswordHash))
        ], SchemeName));
    }

    /// <summary>Checks the identity and credential stamp, including secret rotation and administrator disablement.</summary>
    public bool IsAuthorized(ClaimsPrincipal actor)
    {
        var account = FindAdministrator();
        var stamp = actor.FindFirst(StampClaim)?.Value;
        return actor.Identity?.IsAuthenticated == true && actor.Identity.AuthenticationType == SchemeName &&
               actor.IsInRole("Administrator") && account is not null && stamp is { Length: 64 } &&
               CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(stamp), Encoding.ASCII.GetBytes(Stamp(account.PasswordHash)));
    }

    /// <summary>Rejects imports from unauthenticated or revoked administrator sessions.</summary>
    public void RequireAdministrator(ClaimsPrincipal actor)
    {
        if (!IsAuthorized(actor))
        {
            throw new UnauthorizedAccessException("Administrator credentials are missing, revoked, or invalid.");
        }
    }

    private string Stamp(string secret)
    {
        return Convert.ToHexString(HMACSHA256.HashData(_stampKey, Encoding.UTF8.GetBytes(secret)));
    }
}