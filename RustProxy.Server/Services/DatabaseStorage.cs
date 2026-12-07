using Microsoft.Data.Sqlite;
using SqlSugar;
using RustProxy.Core.Storage;

namespace RustProxy.Server.Services;

/// <summary>Separates metadata from resource objects and preserves the original legacy database during migration.</summary>
public static class DatabaseStorage
{
    public static void UpgradeOptionalColumns(ISqlSugarClient database)
    {
        MakeNullable(database, "Packages", "Source");
        MakeNullable(database, "PackageCargoDependencies", "Checksum");
    }

    private static void MakeNullable(ISqlSugarClient database, string table, string name)
    {
        var column = database.DbMaintenance.GetColumnInfosByTableName(table, false)
            .Single(item => item.DbColumnName.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (!column.IsNullable)
        {
            column.IsNullable = true;
            database.DbMaintenance.UpdateColumn(table, column);
        }
    }

    /// <summary>Returns the private SQLite path, taking a consistent SQLite backup of a legacy database when needed.</summary>
    public static string Prepare(string contentRoot)
    {
        var root = Path.Combine(contentRoot, "data");
        PathSafety.RejectLink(root);
        Directory.CreateDirectory(root);
        var target = PathSafety.Resolve(root, "metadata/rustproxy.db");
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        var legacy = PathSafety.Resolve(root, "rustproxy.db");
        if (!File.Exists(target) && File.Exists(legacy))
        {
            var temporary = target + ".migration-" + Guid.NewGuid().ToString("N");
            try
            {
                using (var source = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = legacy, Mode = SqliteOpenMode.ReadOnly }.ToString()))
                using (var destination = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = temporary }.ToString()))
                {
                    source.Open();
                    destination.Open();
                    source.BackupDatabase(destination);
                }

                SqliteConnection.ClearAllPools();
                File.Move(temporary, target);
            }
            finally
            {
                PackageStore.DeleteTemporary(temporary);
            }
        }

        return target;
    }
}