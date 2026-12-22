using Microsoft.AspNetCore.Authentication;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Net;
using System.Threading.RateLimiting;

if (args.Contains("--run-tests", StringComparer.Ordinal))
{
    var passed = LibraryManagementSystem.Tests.BusinessLogicTests.Run();
    Environment.Exit(passed ? 0 : 1);
    return;
}

var builder = WebApplication.CreateBuilder(args);

var keysFolder = Path.Combine(builder.Environment.ContentRootPath, "obj", "dataprotection");
Directory.CreateDirectory(keysFolder);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
    .SetApplicationName("ShelfwiseLibrary");
var resetTokenMinutes = Math.Clamp(builder.Configuration.GetValue("Email:ResetTokenLifetimeMinutes", 60), 5, 1440);
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
    options.TokenLifespan = TimeSpan.FromMinutes(resetTokenMinutes));
builder.Services.Configure<EmailSettings>(options =>
{
    builder.Configuration.GetSection("Email").Bind(options);

    // Resolve any configuration key mismatch (including Email:Smtp:Port vs mail:Smtp:Port, Email:SmtpHost, etc.)
    var host = builder.Configuration["Email:Smtp:Host"]
            ?? builder.Configuration["Email:SmtpHost"]
            ?? builder.Configuration["mail:Smtp:Host"]
            ?? builder.Configuration["mail:SmtpHost"]
            ?? builder.Configuration["Smtp:Host"];
    if (!string.IsNullOrWhiteSpace(host)) options.SmtpHost = host;

    var portStr = builder.Configuration["Email:Smtp:Port"]
               ?? builder.Configuration["Email:SmtpPort"]
               ?? builder.Configuration["mail:Smtp:Port"]
               ?? builder.Configuration["mail:SmtpPort"]
               ?? builder.Configuration["Smtp:Port"];
    if (int.TryParse(portStr, out var port)) options.SmtpPort = port;

    var sslStr = builder.Configuration["Email:Smtp:EnableSsl"]
              ?? builder.Configuration["Email:EnableSsl"]
              ?? builder.Configuration["mail:Smtp:EnableSsl"]
              ?? builder.Configuration["mail:EnableSsl"]
              ?? builder.Configuration["Smtp:EnableSsl"];
    if (bool.TryParse(sslStr, out var ssl)) options.EnableSsl = ssl;

    var user = builder.Configuration["Email:Smtp:Username"]
            ?? builder.Configuration["Email:Username"]
            ?? builder.Configuration["mail:Smtp:Username"]
            ?? builder.Configuration["mail:Username"]
            ?? builder.Configuration["Smtp:Username"];
    if (!string.IsNullOrWhiteSpace(user)) options.Username = user;

    var pass = builder.Configuration["Email:Smtp:Password"]
            ?? builder.Configuration["Email:Password"]
            ?? builder.Configuration["mail:Smtp:Password"]
            ?? builder.Configuration["mail:Password"]
            ?? builder.Configuration["Smtp:Password"];
    if (!string.IsNullOrWhiteSpace(pass)) options.Password = pass;

    var from = builder.Configuration["Email:FromAddress"]
            ?? builder.Configuration["mail:FromAddress"];
    if (!string.IsNullOrWhiteSpace(from)) options.FromAddress = from;

    var fromName = builder.Configuration["Email:FromName"]
                ?? builder.Configuration["mail:FromName"];
    if (!string.IsNullOrWhiteSpace(fromName)) options.FromName = fromName;
});

var dbProvider = builder.Configuration.GetValue<string>("DatabaseProvider");

if (string.Equals(dbProvider, "SqlServer", StringComparison.OrdinalIgnoreCase))
{
    var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
        ?? builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException(
            "DatabaseProvider is SqlServer but connection string is not set in environment or configuration.");

    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
}
else if (string.IsNullOrWhiteSpace(dbProvider)
         || string.Equals(dbProvider, "Sqlite", StringComparison.OrdinalIgnoreCase))
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    var sqliteConnection = string.IsNullOrWhiteSpace(connectionString) || !connectionString.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase)
        ? "Data Source=library.db"
        : connectionString;
    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(sqliteConnection));
}
else
{
    throw new InvalidOperationException($"Unsupported DatabaseProvider '{dbProvider}'. Use SqlServer or Sqlite.");
}

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 10;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddTokenProvider<EmailOtpTwoFactorTokenProvider>("EmailOtp");

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "LibraryManagement.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.Events = new Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationEvents
    {
        OnValidatePrincipal = async context =>
        {
            var sessionService = context.HttpContext.RequestServices.GetRequiredService<ISessionTrackingService>();
            var sessionId = context.Principal?.FindFirst(SessionTrackingService.SessionClaimType)?.Value;
            var userId = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(sessionId) && !string.IsNullOrEmpty(userId))
            {
                var isValid = await sessionService.IsSessionValidAsync(sessionId, userId, context.HttpContext.RequestAborted);
                if (!isValid)
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
                }
            }
        }
    };
});

builder.Services.Configure<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>(IdentityConstants.ExternalScheme, options =>
{
    options.Cookie.Name = "LibraryManagement.External";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});

var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    builder.Services.AddAuthentication()
        .AddGoogle(options =>
        {
            options.ClientId = googleClientId;
            options.ClientSecret = googleClientSecret;
            options.CallbackPath = "/signin-google";
            options.SignInScheme = IdentityConstants.ExternalScheme;
            options.SaveTokens = true;
            options.ClaimActions.MapJsonKey("email_verified", "email_verified");
            options.ClaimActions.MapJsonKey("picture", "picture");
            options.Events.OnRemoteFailure = context =>
            {
                var errorMsg = context.Failure?.Message ?? "Google sign-in was cancelled or failed.";
                context.Response.Redirect("/Account/Login?remoteError=" + Uri.EscapeDataString(errorMsg));
                context.HandleResponse();
                return Task.CompletedTask;
            };
        });
}

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});

builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddScoped<DbInitializer>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<CirculationService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<SettingsService>();
builder.Services.AddScoped<ReportingService>();
builder.Services.AddScoped<CustomerImportService>();
builder.Services.AddScoped<DigitalDocumentService>();
builder.Services.AddScoped<PaperStorageService>();
builder.Services.AddScoped<MarketplaceService>();
builder.Services.AddScoped<ActivityLogService>();
builder.Services.AddHttpClient(BrevoApiEmailSender.HttpClientName, client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddScoped<SmtpEmailSender>();
builder.Services.AddScoped<BrevoApiEmailSender>();
builder.Services.AddScoped<IShelfwiseEmailSender>(sp =>
{
    var emailOptions = sp.GetRequiredService<IOptions<EmailSettings>>().Value;
    return !string.IsNullOrWhiteSpace(emailOptions.BrevoApiKey)
        ? sp.GetRequiredService<BrevoApiEmailSender>()
        : sp.GetRequiredService<SmtpEmailSender>();
});
builder.Services.AddScoped<IOtpSecurityService, OtpSecurityService>();
builder.Services.AddScoped<ISessionTrackingService, SessionTrackingService>();
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<ActivityLogRetentionOptions>(builder.Configuration.GetSection("ActivityLogRetention"));
builder.Services.AddHostedService<ActivityLogRetentionService>();
builder.Services.AddSingleton<LibraryCalendar>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("password-recovery", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(15),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("email-confirmation", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(15),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    // Trust private/CGNAT reverse-proxy hops (e.g., Render edge proxy) in addition to loopback
    options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("10.0.0.0/8"));
    options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("172.16.0.0/12"));
    options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("192.168.0.0/16"));
    options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("100.64.0.0/10"));
});

var app = builder.Build();

if (args.Contains("--migrate-to-sql-server", StringComparer.Ordinal))
{
    var idx = Array.IndexOf(args, "--migrate-to-sql-server");
    var targetConn = idx + 1 < args.Length ? args[idx + 1] : builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(targetConn))
    {
        Console.WriteLine("[FAIL] Please provide the target SQL Server connection string: --migrate-to-sql-server \"<connectionString>\"");
        Environment.Exit(1);
        return;
    }

    var success = await LibraryManagementSystem.Data.DataMigrationEngine.MigrateAsync("library.db", targetConn);
    Environment.Exit(success ? 0 : 1);
    return;
}

if (args.Contains("--probe-sql-server", StringComparer.Ordinal))
{
    await LibraryManagementSystem.Tests.SqlServerProbe.RunAsync(builder.Services, builder.Configuration);
    Environment.Exit(0);
    return;
}

if (args.Contains("--smtp-live-test", StringComparer.Ordinal))
{
    var passed = await LibraryManagementSystem.Tests.LiveSmtpVerification.RunAsync(builder.Services, builder.Configuration);
    Environment.Exit(passed ? 0 : 1);
    return;
}

if (args.Contains("--inspect-admin-account", StringComparer.Ordinal))
{
    if (!app.Environment.IsDevelopment()
        || !string.Equals(dbProvider, "SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        app.Logger.LogError("Admin inspection is available only in Development with DatabaseProvider=SqlServer.");
        Environment.Exit(1);
        return;
    }

    try
    {
        await using var inspectionScope = app.Services.CreateAsyncScope();
        var inspected = await AdminAccountRecovery.InspectAsync(inspectionScope.ServiceProvider);
        Environment.Exit(inspected ? 0 : 1);
    }
    catch (Exception exception)
    {
        app.Logger.LogError("Admin inspection failed with {ExceptionType}; credentials were not logged.",
            exception.GetType().Name);
        Environment.Exit(1);
    }
    return;
}

if (args.Contains("--recover-admin-account", StringComparer.Ordinal))
{
    var confirmation = Environment.GetEnvironmentVariable("SHELFWISE_CONFIRM_ADMIN_RECOVERY");
    if (!app.Environment.IsDevelopment()
        || !string.Equals(dbProvider, "SqlServer", StringComparison.OrdinalIgnoreCase)
        || !string.Equals(confirmation, AdminAccountRecovery.RequiredConfirmation, StringComparison.Ordinal))
    {
        app.Logger.LogError("Admin recovery requires Development, SQL Server, and SHELFWISE_CONFIRM_ADMIN_RECOVERY=admin@shelfwise.local. No account was changed.");
        Environment.Exit(1);
        return;
    }

    try
    {
        var recoveryPassword = Environment.GetEnvironmentVariable("SHELFWISE_ADMIN_RECOVERY_PASSWORD");
        await using var recoveryScope = app.Services.CreateAsyncScope();
        var reset = await AdminAccountRecovery.RecoverAsync(recoveryScope.ServiceProvider, recoveryPassword);
        Environment.Exit(reset ? 0 : 1);
    }
    catch (Exception exception)
    {
        app.Logger.LogError("Admin recovery failed with {ExceptionType}; passwords and credentials were not logged.",
            exception.GetType().Name);
        Environment.Exit(1);
    }
    return;
}

if (args.Contains("--run-sqlserver-smoke", StringComparer.Ordinal))
{
    var passed = await LibraryManagementSystem.Tests.SqlServerIntegrationSmokeTests.RunAsync(app.Services);
    Environment.Exit(passed ? 0 : 1);
    return;
}

if (args.Contains("--generate-test-excel", StringComparer.Ordinal))
{
    var outputPath = args.SkipWhile(a => a != "--generate-test-excel").Skip(1).FirstOrDefault()
        ?? "test_bulk_upload.xlsx";
    using var wb = new ClosedXML.Excel.XLWorkbook();
    var ws = wb.Worksheets.Add("Members");
    ws.Cell(1, 1).Value = "Full Name *";
    ws.Cell(1, 2).Value = "Email Address *";
    ws.Cell(1, 3).Value = "Phone Number";
    ws.Cell(1, 4).Value = "Residential Address";
    ws.Cell(1, 5).Value = "Notes";

    var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    ws.Cell(2, 1).Value = "Dr. Alan Turing";
    ws.Cell(2, 2).Value = $"alan.turing.{ts}@bletchley.test";
    ws.Cell(2, 3).Value = "+44 1908 640404";
    ws.Cell(2, 4).Value = "The Mansion, Bletchley Park";

    ws.Cell(3, 1).Value = "Countess Ada Lovelace";
    ws.Cell(3, 2).Value = $"ada.lovelace.{ts}@analytical.test";
    ws.Cell(3, 3).Value = "+44 20 7123 4567";
    ws.Cell(3, 4).Value = "12 St. James's Square, London";

    ws.Cell(4, 1).Value = "Alan Turing Clone";
    ws.Cell(4, 2).Value = $"alan.turing.{ts}@bletchley.test";
    ws.Cell(4, 3).Value = "+44 1908 640405";

    ws.Cell(5, 1).Value = "Existing Admin";
    ws.Cell(5, 2).Value = "admin@shelfwise.local";

    ws.Cell(6, 1).Value = "";
    ws.Cell(6, 2).Value = $"noname.{ts}@test.com";

    ws.Cell(7, 1).Value = "Bad Email Guy";
    ws.Cell(7, 2).Value = "notanemail";

    ws.Cell(8, 1).Value = "=SUM(1+1)";
    ws.Cell(8, 2).Value = $"formula.{ts}@test.com";

    wb.SaveAs(outputPath);
    Console.WriteLine($"[GENERATED TEST EXCEL] File written to {outputPath}");
    Environment.Exit(0);
    return;
}

if (args.Contains("--initialize-database", StringComparer.Ordinal))
{
    try
    {
        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DbInitializer>().InitializeAsync();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("[INITIALIZATION COMPLETE] Database configured, roles seeded, and initial administrator provisioned.");
        Console.ResetColor();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[DATABASE INITIALIZATION FAILED] Could not initialize database: {ex.Message}");
        Console.ResetColor();
        Environment.Exit(1);
    }
    return;
}

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    await using var devInitScope = app.Services.CreateAsyncScope();
    await devInitScope.ServiceProvider.GetRequiredService<DbInitializer>().InitializeAsync();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<ActiveMemberMiddleware>();
app.UseAuthorization();
app.UseMiddleware<CorrelationAuditMiddleware>();

app.MapGet("/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
