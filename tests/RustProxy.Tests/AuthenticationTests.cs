using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RustProxy.Server.Entities;
using RustProxy.Server.Security;
using SqlSugar;

namespace RustProxy.Tests;

[TestClass]
public sealed class AuthenticationTests
{
    [TestMethod]
    public void StoredPasswordSurvivesInitializationAndRotationRevokesSessions()
    {
        using var workspace = new TestWorkspace();
        using var database = new SqlSugarScope(new ConnectionConfig
        {
            ConnectionString = $"Data Source={workspace.PathFor("auth.sqlite")}",
            DbType = DbType.Sqlite,
            IsAutoCloseConnection = true
        });
        var access = new AdministratorAccess(database);
        access.Initialize();
        var principal = access.Authenticate("admin", "admin")!;
        access.IsAuthorized(principal).Should().BeTrue();
        var account = database.Queryable<AdministratorAccount>().Single();
        account.PasswordHash.Should().NotBe("admin");
        account.PasswordHash = new PasswordHasher<AdministratorAccount>().HashPassword(account, "changed");
        database.Updateable(account).ExecuteCommand();
        access.Initialize();
        access.IsAuthorized(principal).Should().BeFalse();
        access.Authenticate("admin", "admin").Should().BeNull();
        principal = access.Authenticate("admin", "changed")!;
        access.IsAuthorized(principal).Should().BeTrue();
        new AdministratorAccess(database).IsAuthorized(principal).Should().BeFalse();
        access.Authenticate("other", "changed").Should().BeNull();
        var forged = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, "Administrator")], AdministratorAccess.SchemeName));
        access.IsAuthorized(forged).Should().BeFalse();
        database.Deleteable<AdministratorAccount>().ExecuteCommand();
        access.IsAuthorized(principal).Should().BeFalse();
    }
}