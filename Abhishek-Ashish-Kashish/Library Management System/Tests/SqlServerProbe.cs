using LibraryManagementSystem.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Tests;

public static class SqlServerProbe
{
    public static async Task RunAsync(IServiceCollection services, IConfiguration configuration)
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("       SQL SERVER & SQLITE ARCHITECTURE AUDIT     ");
        Console.WriteLine("==================================================");

        // 1. Inspect SQLite library.db
        Console.WriteLine("\n--- 1. AUDITING SQLITE (library.db) ---");
        try
        {
            var sqliteOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite("Data Source=library.db")
                .Options;

            await using var sqliteDb = new ApplicationDbContext(sqliteOptions);
            var usersCount = await sqliteDb.Users.CountAsync();
            var rolesCount = await sqliteDb.Roles.CountAsync();
            var membersCount = await sqliteDb.Members.CountAsync();
            var booksCount = await sqliteDb.Books.CountAsync();
            var categoriesCount = await sqliteDb.Categories.CountAsync();
            var issuesCount = await sqliteDb.IssueRecords.CountAsync();
            var paymentsCount = await sqliteDb.FinePayments.CountAsync();
            var digitalBooksCount = await sqliteDb.DigitalBooks.CountAsync();
            var notesCount = await sqliteDb.UserNotes.CountAsync();
            var annotationsCount = await sqliteDb.BookAnnotations.CountAsync();
            var bookmarksCount = await sqliteDb.BookBookmarks.CountAsync();
            var progressCount = await sqliteDb.ReadingProgresses.CountAsync();
            var papersCount = await sqliteDb.ResearchPapers.CountAsync();
            var paperVersionsCount = await sqliteDb.PaperVersions.CountAsync();
            var paperOrdersCount = await sqliteDb.PaperOrders.CountAsync();
            var auditLogsCount = await sqliteDb.SecurityAuditLogs.CountAsync();
            var activityLogsCount = await sqliteDb.UserActivityLogs.CountAsync();
            var otpChallengesCount = await sqliteDb.EmailOtpChallenges.CountAsync();
            var sessionsCount = await sqliteDb.UserSessions.CountAsync();

            Console.WriteLine($"[SQLite] AspNetUsers          : {usersCount}");
            Console.WriteLine($"[SQLite] AspNetRoles          : {rolesCount}");
            Console.WriteLine($"[SQLite] Members              : {membersCount}");
            Console.WriteLine($"[SQLite] Books                : {booksCount}");
            Console.WriteLine($"[SQLite] Categories           : {categoriesCount}");
            Console.WriteLine($"[SQLite] IssueRecords         : {issuesCount}");
            Console.WriteLine($"[SQLite] FinePayments         : {paymentsCount}");
            Console.WriteLine($"[SQLite] DigitalBooks         : {digitalBooksCount}");
            Console.WriteLine($"[SQLite] UserNotes            : {notesCount}");
            Console.WriteLine($"[SQLite] BookAnnotations     : {annotationsCount}");
            Console.WriteLine($"[SQLite] BookBookmarks        : {bookmarksCount}");
            Console.WriteLine($"[SQLite] ReadingProgresses    : {progressCount}");
            Console.WriteLine($"[SQLite] ResearchPapers       : {papersCount}");
            Console.WriteLine($"[SQLite] PaperVersions        : {paperVersionsCount}");
            Console.WriteLine($"[SQLite] PaperOrders          : {paperOrdersCount}");
            Console.WriteLine($"[SQLite] SecurityAuditLogs    : {auditLogsCount}");
            Console.WriteLine($"[SQLite] UserActivityLogs     : {activityLogsCount}");
            Console.WriteLine($"[SQLite] EmailOtpChallenges   : {otpChallengesCount}");
            Console.WriteLine($"[SQLite] UserSessions         : {sessionsCount}");

            var totalRows = usersCount + rolesCount + membersCount + booksCount + categoriesCount + issuesCount +
                            paymentsCount + digitalBooksCount + notesCount + annotationsCount + bookmarksCount +
                            progressCount + papersCount + paperVersionsCount + paperOrdersCount + auditLogsCount +
                            activityLogsCount + otpChallengesCount + sessionsCount;
            Console.WriteLine($"[SQLite] TOTAL DATA ROWS      : {totalRows}");

            // List users
            Console.WriteLine("\n[SQLite] Existing User Accounts:");
            var userList = await sqliteDb.Users.Select(u => new { u.Id, u.UserName, u.Email, u.EmailConfirmed }).ToListAsync();
            foreach (var u in userList)
            {
                var roles = await (from ur in sqliteDb.UserRoles
                                   join r in sqliteDb.Roles on ur.RoleId equals r.Id
                                   where ur.UserId == u.Id
                                   select r.Name).ToListAsync();
                Console.WriteLine($"  - User: {u.Email} | Confirmed: {u.EmailConfirmed} | Roles: [{string.Join(", ", roles)}]");
            }

            // List members
            Console.WriteLine("\n[SQLite] Existing Member Profiles:");
            var memberList = await sqliteDb.Members.Select(m => new { m.Id, m.FullName, m.PhoneNumber, m.IsActive }).ToListAsync();
            foreach (var m in memberList)
            {
                Console.WriteLine($"  - Member #{m.Id}: {m.FullName} | Phone: {m.PhoneNumber} | Active: {m.IsActive}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SQLite] Failed to query library.db: {ex.Message}");
        }

        // 2. Probe Potential SQL Server Instances
        Console.WriteLine("\n--- 2. PROBING SQL SERVER INSTANCES ---");
        var candidates = new[]
        {
            ("Localhost Default", "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"),
            ("127.0.0.1 Default", "Server=127.0.0.1;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"),
            ("Dot (.) Default", "Server=.;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"),
            ("Localhost SQLEXPRESS", "Server=localhost\\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"),
            ("Dot SQLEXPRESS", "Server=.\\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"),
            ("MSSQLLocalDB", "Server=(localdb)\\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"),
            ("v11.0 LocalDB", "Server=(localdb)\\v11.0;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"),
            ("Environment Configured", Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ?? "")
        };

        string? activeConnStr = null;

        foreach (var (name, connStr) in candidates)
        {
            if (string.IsNullOrWhiteSpace(connStr)) continue;
            try
            {
                await using var conn = new SqlConnection(connStr);
                await conn.OpenAsync();
                Console.WriteLine($"[PASS] Connected successfully to SQL Server [{name}]! Version: {conn.ServerVersion}");

                // List databases
                await using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT name FROM sys.databases WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb')";
                await using var reader = await cmd.ExecuteReaderAsync();
                var dbs = new List<string>();
                while (await reader.ReadAsync())
                {
                    dbs.Add(reader.GetString(0));
                }
                Console.WriteLine($"       User Databases: {(dbs.Count == 0 ? "<None>" : string.Join(", ", dbs))}");

                if (activeConnStr == null) activeConnStr = connStr;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FAIL] SQL Server [{name}]: {ex.Message.Split('\n')[0].Trim()}");
            }
        }

        Console.WriteLine("\n==================================================");
        Console.WriteLine("            AUDIT PROBE COMPLETED                 ");
        Console.WriteLine("==================================================");
    }
}
