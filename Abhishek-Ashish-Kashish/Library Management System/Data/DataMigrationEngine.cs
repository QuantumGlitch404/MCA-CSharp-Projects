using System.Data;
using LibraryManagementSystem.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data;

public static class DataMigrationEngine
{
    public static async Task<bool> MigrateAsync(string sqlitePath, string sqlServerConnStr)
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("  SHELFWISE SQL SERVER 2022 DATA MIGRATION ENGINE ");
        Console.WriteLine("==================================================");

        if (!File.Exists(sqlitePath))
        {
            Console.WriteLine($"[FAIL] Source SQLite file not found: {sqlitePath}");
            return false;
        }

        Console.WriteLine($"[Source] SQLite Database: {sqlitePath}");
        Console.WriteLine($"[Target] SQL Server     : {MaskConnectionString(sqlServerConnStr)}");

        // Step 1: Ensure Target Database Schema via EF Core Migrations
        Console.WriteLine("\n[Step 1/4] Applying EF Core SQL Server migrations on target database...");
        var sqlServerOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(sqlServerConnStr)
            .Options;

        try
        {
            await using var destDb = new ApplicationDbContext(sqlServerOptions);
            await destDb.Database.MigrateAsync();
            Console.WriteLine("[PASS] EF Core migrations applied successfully on SQL Server!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[FAIL] Failed to apply EF Core migrations on SQL Server: {ex.Message}");
            return false;
        }

        // Step 2: Open Source and Destination Connections
        Console.WriteLine("\n[Step 2/4] Connecting to source and destination databases...");
        await using var srcConn = new SqliteConnection($"Data Source={sqlitePath}");
        await srcConn.OpenAsync();

        await using var destConn = new SqlConnection(sqlServerConnStr);
        await destConn.OpenAsync();
        Console.WriteLine("[PASS] Both database connections established.");

        // Step 3: Copy tables in foreign key dependency order
        Console.WriteLine("\n[Step 3/4] Copying data tables in foreign-key dependency order...");

        var tablesInOrder = new[]
        {
            // Identity core
            ("AspNetRoles", false),
            ("AspNetUsers", false),
            ("AspNetUserRoles", false),
            ("AspNetUserClaims", true),
            ("AspNetUserLogins", false),
            ("AspNetUserTokens", false),

            // Library Core
            ("Categories", true),
            ("Books", true),
            ("Members", true),
            ("LibrarySettings", true),
            ("MarketplaceSettings", true),

            // Digital Library & Annotations
            ("DigitalBooks", true),
            ("UserNotes", true),
            ("BookAnnotations", true),
            ("BookBookmarks", true),
            ("ReadingProgresses", true),

            // Circulation
            ("IssueRecords", true),
            ("FinePayments", true),

            // Batch & Marketplace
            ("CustomerImportBatches", true),
            ("CustomerImportRows", true),
            ("ResearchPapers", true),
            ("PaperVersions", true),
            ("PaperOrders", true),
            ("PaperCopyrightReports", true),

            // Security & Logs
            ("UserActivityLogs", true),
            ("SecurityAuditLogs", true),
            ("EmailOtpChallenges", true),
            ("UserSessions", false)
        };

        var totalCopied = 0;

        foreach (var (table, hasIdentity) in tablesInOrder)
        {
            try
            {
                var rowCount = await CopyTableAsync(srcConn, destConn, table, hasIdentity);
                Console.WriteLine($"  -> Transferred {table.PadRight(28)} : {rowCount} rows");
                totalCopied += rowCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FAIL] Failed transferring table {table}: {ex.Message}");
                return false;
            }
        }

        Console.WriteLine($"\n[PASS] Data transfer completed! Total rows migrated: {totalCopied}");

        // Step 4: Verification of Row Counts & Identity Integrity
        Console.WriteLine("\n[Step 4/4] Verifying table row counts and data parity...");
        var allPassed = true;

        foreach (var (table, _) in tablesInOrder)
        {
            await using var srcCmd = srcConn.CreateCommand();
            srcCmd.CommandText = $"SELECT COUNT(*) FROM [{table}]";
            var srcCount = Convert.ToInt32(await srcCmd.ExecuteScalarAsync());

            await using var destCmd = destConn.CreateCommand();
            destCmd.CommandText = $"SELECT COUNT(*) FROM [{table}]";
            var destCount = Convert.ToInt32(await destCmd.ExecuteScalarAsync());

            if (srcCount != destCount)
            {
                Console.WriteLine($"[MISMATCH] {table}: SQLite has {srcCount}, SQL Server has {destCount}");
                allPassed = false;
            }
        }

        if (allPassed)
        {
            Console.WriteLine("[PASS] All 28 table row counts match with 100% parity!");
            Console.WriteLine("==================================================");
            Console.WriteLine("       DATA MIGRATION COMPLETED SUCCESSFULLY      ");
            Console.WriteLine("==================================================");
            return true;
        }
        else
        {
            Console.WriteLine("[FAIL] Table verification detected discrepancies.");
            return false;
        }
    }

    private static async Task<int> CopyTableAsync(SqliteConnection srcConn, SqlConnection destConn, string table, bool hasIdentity)
    {
        // 1. Check if source table exists in SQLite
        await using var checkCmd = srcConn.CreateCommand();
        checkCmd.CommandText = $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}'";
        var exists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0;
        if (!exists) return 0;

        // 2. Fetch rows from SQLite
        await using var selectCmd = srcConn.CreateCommand();
        selectCmd.CommandText = $"SELECT * FROM [{table}]";
        await using var reader = await selectCmd.ExecuteReaderAsync();

        var columns = new List<string>();
        for (var i = 0; i < reader.FieldCount; i++)
        {
            columns.Add(reader.GetName(i));
        }

        if (columns.Count == 0) return 0;

        var rowsTransferred = 0;

        // 3. Insert into SQL Server
        await using var trans = (SqlTransaction)await destConn.BeginTransactionAsync();

        try
        {
            if (hasIdentity)
            {
                await using var identOn = destConn.CreateCommand();
                identOn.Transaction = trans;
                identOn.CommandText = $"SET IDENTITY_INSERT [{table}] ON;";
                await identOn.ExecuteNonQueryAsync();
            }

            var colList = string.Join(", ", columns.Select(c => $"[{c}]"));
            var paramList = string.Join(", ", columns.Select((c, i) => $"@p{i}"));
            var insertSql = $"INSERT INTO [{table}] ({colList}) VALUES ({paramList});";

            while (await reader.ReadAsync())
            {
                await using var insertCmd = destConn.CreateCommand();
                insertCmd.Transaction = trans;
                insertCmd.CommandText = insertSql;

                for (var i = 0; i < columns.Count; i++)
                {
                    var val = reader.GetValue(i);
                    var p = insertCmd.Parameters.AddWithValue($"@p{i}", val ?? DBNull.Value);
                    if (val is null || val == DBNull.Value)
                    {
                        p.Value = DBNull.Value;
                    }
                }

                await insertCmd.ExecuteNonQueryAsync();
                rowsTransferred++;
            }

            if (hasIdentity)
            {
                await using var identOff = destConn.CreateCommand();
                identOff.Transaction = trans;
                identOff.CommandText = $"SET IDENTITY_INSERT [{table}] OFF;";
                await identOff.ExecuteNonQueryAsync();
            }

            await trans.CommitAsync();
            return rowsTransferred;
        }
        catch
        {
            await trans.RollbackAsync();
            throw;
        }
    }

    private static string MaskConnectionString(string connStr)
    {
        var builder = new SqlConnectionStringBuilder(connStr);
        if (!string.IsNullOrEmpty(builder.Password)) builder.Password = "********";
        return builder.ToString();
    }
}
