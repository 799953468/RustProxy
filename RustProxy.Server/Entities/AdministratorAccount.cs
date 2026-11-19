using SqlSugar;

namespace RustProxy.Server.Entities;

/// <summary>Administrator credentials in the metadata database.</summary>
[SugarTable("AdministratorAccounts")]
public sealed class AdministratorAccount
{
    [SugarColumn(IsPrimaryKey = true)] public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}