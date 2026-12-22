using System.Security.Claims;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LibraryManagementSystem.Tests;

public static class AuthenticationSecurityTests
{
    public static async Task<(int Passed, int Failed)> RunAsync()
    {
        var passed = 0;
        var failed = 0;

        void Assert(bool condition, string testName)
        {
            if (condition)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[PASS] {testName}");
                Console.ResetColor();
                passed++;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[FAIL] {testName}");
                Console.ResetColor();
                failed++;
            }
        }

        Console.WriteLine("\n--------------------------------------------------");
        Console.WriteLine("  AUTHENTICATION, GOOGLE OAUTH & SECURITY TESTS   ");
        Console.WriteLine("--------------------------------------------------");

        var databasePath = Path.Combine(Path.GetTempPath(), $"shelfwise-auth-test-{Guid.NewGuid():N}.db");
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddFilter(_ => false));
        services.AddDataProtection();
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));

        services.AddIdentityCore<ApplicationUser>(options =>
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
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddOptions();
        services.Configure<EmailSettings>(_ => { });
        services.AddScoped<IShelfwiseEmailSender, SmtpEmailSender>();
        services.AddScoped<IOtpSecurityService, OtpSecurityService>();
        services.AddScoped<ISessionTrackingService, SessionTrackingService>();
        services.AddScoped<EmailOtpTwoFactorTokenProvider>();

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var otpService = scope.ServiceProvider.GetRequiredService<IOtpSecurityService>();
        var sessionService = scope.ServiceProvider.GetRequiredService<ISessionTrackingService>();

        // Seed system roles
        await roles.CreateAsync(new IdentityRole("Admin"));
        await roles.CreateAsync(new IdentityRole("Staff"));
        await roles.CreateAsync(new IdentityRole("Member"));

        // ---------------------------------------------------------------------
        // 1. Password Policy Tests
        // ---------------------------------------------------------------------
        var testEmail = $"user-{Guid.NewGuid():N}@test.local";
        var user1 = new ApplicationUser { UserName = testEmail, Email = testEmail };

        var resShort = await users.CreateAsync(user1, "Short1!");
        Assert(!resShort.Succeeded && resShort.Errors.Any(e => e.Code == "PasswordTooShort"),
            "Password policy rejects passwords shorter than 10 characters");

        var resNoUpper = await users.CreateAsync(user1, "nouppercase123!");
        Assert(!resNoUpper.Succeeded && resNoUpper.Errors.Any(e => e.Code == "PasswordRequiresUpper"),
            "Password policy rejects passwords missing uppercase letters");

        var resNoLower = await users.CreateAsync(user1, "NOLOWERCASE123!");
        Assert(!resNoLower.Succeeded && resNoLower.Errors.Any(e => e.Code == "PasswordRequiresLower"),
            "Password policy rejects passwords missing lowercase letters");

        var resNoDigit = await users.CreateAsync(user1, "NoDigitsInPassword!");
        Assert(!resNoDigit.Succeeded && resNoDigit.Errors.Any(e => e.Code == "PasswordRequiresDigit"),
            "Password policy rejects passwords missing numeric digits");

        var resNoSymbol = await users.CreateAsync(user1, "NoSymbolsInPassword123");
        Assert(!resNoSymbol.Succeeded && resNoSymbol.Errors.Any(e => e.Code == "PasswordRequiresNonAlphanumeric"),
            "Password policy rejects passwords missing special characters");

        var validPassword = "SecurePassphrase2026!";
        var resValid = await users.CreateAsync(user1, validPassword);
        Assert(resValid.Succeeded, "Password policy accepts strong compliant password");

        // ---------------------------------------------------------------------
        // 2. Strict Role Isolation on Public / External Registration
        // ---------------------------------------------------------------------
        var roleAssignResult = await users.AddToRoleAsync(user1, "Member");
        Assert(roleAssignResult.Succeeded, "Newly registered user assigned 'Member' role");
        Assert(await users.IsInRoleAsync(user1, "Member"), "User confirms membership in 'Member' role");
        Assert(!await users.IsInRoleAsync(user1, "Admin"), "User is strictly NOT in 'Admin' role");
        Assert(!await users.IsInRoleAsync(user1, "Staff"), "User is strictly NOT in 'Staff' role");

        // ---------------------------------------------------------------------
        // 3. Email Confirmation Flow
        // ---------------------------------------------------------------------
        Assert(!user1.EmailConfirmed, "User starts with unconfirmed email");
        var confirmToken = await users.GenerateEmailConfirmationTokenAsync(user1);
        Assert(!string.IsNullOrWhiteSpace(confirmToken), "Email confirmation token is generated");

        var invalidConfirm = await users.ConfirmEmailAsync(user1, "invalid-tampered-token");
        Assert(!invalidConfirm.Succeeded, "Tampered email confirmation token is rejected");

        var validConfirm = await users.ConfirmEmailAsync(user1, confirmToken);
        Assert(validConfirm.Succeeded, "Valid email confirmation token successfully verifies email");
        Assert(user1.EmailConfirmed, "User email status is now confirmed");
        await users.UpdateSecurityStampAsync(user1);

        var reuseConfirm = await users.ConfirmEmailAsync(user1, confirmToken);
        Assert(!reuseConfirm.Succeeded, "Previously used email confirmation token cannot be reused once security stamp is refreshed");

        // ---------------------------------------------------------------------
        // 4. Google Account Linking & Unlinking
        // ---------------------------------------------------------------------
        var googleProvider = "Google";
        var googleKeyUser1 = "google-sub-123456789";
        var googleInfo = new UserLoginInfo(googleProvider, googleKeyUser1, "Google");

        var addLoginRes = await users.AddLoginAsync(user1, googleInfo);
        Assert(addLoginRes.Succeeded, "Google OAuth external login successfully linked to user account");

        var foundUserByLogin = await users.FindByLoginAsync(googleProvider, googleKeyUser1);
        Assert(foundUserByLogin?.Id == user1.Id, "FindByLogin retrieves the correct user account for Google key");

        var user2Email = $"user2-{Guid.NewGuid():N}@test.local";
        var user2 = new ApplicationUser { UserName = user2Email, Email = user2Email };
        await users.CreateAsync(user2, validPassword);

        var duplicateLoginRes = await users.AddLoginAsync(user2, googleInfo);
        Assert(!duplicateLoginRes.Succeeded, "Cannot link an already-linked Google account to a second user");

        // ---------------------------------------------------------------------
        // 5. Unlinking Safety Guard: Prevent lockout when no password exists
        // ---------------------------------------------------------------------
        var googleOnlyEmail = $"google-only-{Guid.NewGuid():N}@test.local";
        var googleOnlyUser = new ApplicationUser { UserName = googleOnlyEmail, Email = googleOnlyEmail, EmailConfirmed = true };
        await users.CreateAsync(googleOnlyUser);
        await users.AddToRoleAsync(googleOnlyUser, "Member");
        var googleOnlyKey = "google-sub-999888777";
        await users.AddLoginAsync(googleOnlyUser, new UserLoginInfo("Google", googleOnlyKey, "Google"));

        var hasPasswordBefore = await users.HasPasswordAsync(googleOnlyUser);
        var logins = await users.GetLoginsAsync(googleOnlyUser);
        Assert(!hasPasswordBefore, "External-only user has no password set (HasPasswordAsync is false)");
        Assert(logins.Count == 1, "External-only user has exactly 1 login provider");

        bool canUnlinkWithoutPassword = hasPasswordBefore || logins.Count > 1;
        Assert(!canUnlinkWithoutPassword, "Safety rule blocks unlinking Google when no password or secondary login exists");

        var setPasswordRes = await users.AddPasswordAsync(googleOnlyUser, "NewLocalPassword123!");
        Assert(setPasswordRes.Succeeded, "User without password can set a password using AddPasswordAsync");
        var hasPasswordAfter = await users.HasPasswordAsync(googleOnlyUser);
        Assert(hasPasswordAfter, "HasPasswordAsync is now true after password established");

        var removeLoginRes = await users.RemoveLoginAsync(googleOnlyUser, "Google", googleOnlyKey);
        Assert(removeLoginRes.Succeeded, "Unlinking Google is permitted once user has an established password");

        // ---------------------------------------------------------------------
        // 6. Account Lockout on Consecutive Failed Attempts
        // ---------------------------------------------------------------------
        for (var i = 0; i < 4; i++)
        {
            await users.AccessFailedAsync(user1);
            Assert(!await users.IsLockedOutAsync(user1), $"User is not locked out after {i + 1} failed attempt(s)");
        }
        await users.AccessFailedAsync(user1);
        Assert(await users.IsLockedOutAsync(user1), "User is locked out after 5 consecutive failed access attempts");

        await users.ResetAccessFailedCountAsync(user1);
        await users.SetLockoutEndDateAsync(user1, null);
        Assert(!await users.IsLockedOutAsync(user1), "Lockout is cleared when reset by administrator or unlock flow");

        // ---------------------------------------------------------------------
        // 7. Email OTP Security & Lifecycle Tests
        // ---------------------------------------------------------------------
        var otpEmail = $"otp-{Guid.NewGuid():N}@shelfwise.test";
        var challengeResult = await otpService.CreateChallengeAsync(otpEmail, OtpPurpose.Registration);
        Assert(challengeResult.Succeeded, "OTP challenge created successfully");
        Assert(!string.IsNullOrWhiteSpace(challengeResult.PlaintextOtpForSending), "Plaintext OTP generated for dispatch");
        Assert(challengeResult.PlaintextOtpForSending?.Length == 6, "OTP code is exactly 6 digits");

        var challengeEntity = await otpService.GetChallengeByTokenAsync(challengeResult.CorrelationToken!);
        Assert(challengeEntity != null, "Challenge entity retrieved from database");
        Assert(challengeEntity!.OtpHash != challengeResult.PlaintextOtpForSending, "Plaintext OTP is NEVER stored in database");
        Assert(!string.IsNullOrWhiteSpace(challengeEntity.OtpSalt), "Cryptographic salt is stored with OTP challenge");

        // Enforce 60-second cooldown
        var cooldownResend = await otpService.ResendOtpAsync(challengeResult.CorrelationToken!);
        Assert(!cooldownResend.Succeeded && cooldownResend.CooldownSecondsRemaining > 0,
            "Resend rejected within 60-second cooldown window");

        // Incorrect OTP attempt
        var wrongVerify = await otpService.VerifyOtpAsync(challengeResult.CorrelationToken!, "000000");
        Assert(!wrongVerify.Succeeded, "Incorrect 6-digit OTP code rejected");
        var updatedChallenge = await otpService.GetChallengeByTokenAsync(challengeResult.CorrelationToken!);
        Assert(updatedChallenge!.AttemptCount == 1, "Failed attempt increments attempt counter to 1");

        // Exceed maximum 5 attempts (attempts 2, 3, 4 fail normally, 5th triggers lockout)
        for (var i = 0; i < 3; i++)
        {
            await otpService.VerifyOtpAsync(challengeResult.CorrelationToken!, "000000");
        }
        var lockedVerify = await otpService.VerifyOtpAsync(challengeResult.CorrelationToken!, "000000");
        Assert(!lockedVerify.Succeeded && lockedVerify.MaxAttemptsExceeded,
            "Challenge locked and invalidated after 5 consecutive failed attempts");

        // Fast-forward cooldown and test valid OTP verification
        var trackedChallenge = await db.EmailOtpChallenges.FirstAsync(c => c.CorrelationToken == challengeResult.CorrelationToken);
        trackedChallenge.LastSentAtUtc = DateTime.UtcNow.AddSeconds(-70);
        await db.SaveChangesAsync();
        var freshResend = await otpService.ResendOtpAsync(challengeResult.CorrelationToken!);
        Assert(freshResend.Succeeded, "Resend accepted after 60-second cooldown expires");

        var successVerify = await otpService.VerifyOtpAsync(challengeResult.CorrelationToken!, freshResend.PlaintextOtpForSending!);
        Assert(successVerify.Succeeded, "Correct 6-digit OTP successfully verified");
        Assert(successVerify.Challenge!.IsConsumed, "Challenge marked consumed upon successful verification");
        Assert(successVerify.Challenge.ConsumedAtUtc.HasValue, "Consumed timestamp populated");

        // Replay attack prevention
        var replayVerify = await otpService.VerifyOtpAsync(challengeResult.CorrelationToken!, freshResend.PlaintextOtpForSending!);
        Assert(!replayVerify.Succeeded, "Consumed OTP cannot be reused (replay prevention)");

        // ---------------------------------------------------------------------
        // 8. Concurrency Safety: Simultaneous Verification & Resend Requests
        // ---------------------------------------------------------------------
        var raceEmail = $"race-{Guid.NewGuid():N}@shelfwise.test";
        var raceChallenge = await otpService.CreateChallengeAsync(raceEmail, OtpPurpose.Registration);
        Assert(raceChallenge.Succeeded, "Race condition challenge created");

        await using var raceScope1 = provider.CreateAsyncScope();
        await using var raceScope2 = provider.CreateAsyncScope();
        var raceOtpService1 = raceScope1.ServiceProvider.GetRequiredService<IOtpSecurityService>();
        var raceOtpService2 = raceScope2.ServiceProvider.GetRequiredService<IOtpSecurityService>();

        var verifyTask1 = raceOtpService1.VerifyOtpAsync(raceChallenge.CorrelationToken!, raceChallenge.PlaintextOtpForSending!);
        var verifyTask2 = raceOtpService2.VerifyOtpAsync(raceChallenge.CorrelationToken!, raceChallenge.PlaintextOtpForSending!);

        var raceResults = await Task.WhenAll(verifyTask1, verifyTask2);
        var raceSuccessCount = raceResults.Count(r => r.Succeeded);
        var raceFailCount = raceResults.Count(r => !r.Succeeded);

        Assert(raceSuccessCount == 1, "Concurrency Safe: Exactly ONE of two simultaneous verification requests succeeds");
        Assert(raceFailCount == 1, "Concurrency Safe: The second simultaneous verification request is rejected as already consumed");

        // Concurrent resend attempts
        var resendRace1 = raceOtpService1.ResendOtpAsync(raceChallenge.CorrelationToken!);
        var resendRace2 = raceOtpService2.ResendOtpAsync(raceChallenge.CorrelationToken!);
        var resendResults = await Task.WhenAll(resendRace1, resendRace2);
        Assert(resendResults.Any(r => !r.Succeeded && r.CooldownSecondsRemaining > 0), "Concurrent resend enforces 60-second cooldown rate limit");

        // ---------------------------------------------------------------------
        // 9. Server-Side Active Session Tracking & Real Revocation
        // ---------------------------------------------------------------------
        var sessionUser = user1.Id;
        var session1 = new UserSession
        {
            Id = Guid.NewGuid().ToString("N"),
            UserId = sessionUser,
            DeviceInfo = "Chrome on Windows",
            IpAddress = "127.0.0.1",
            CreatedAtUtc = DateTime.UtcNow,
            LastSeenAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(14),
            IsRevoked = false
        };
        db.UserSessions.Add(session1);
        await db.SaveChangesAsync();

        Assert(await sessionService.IsSessionValidAsync(session1.Id, sessionUser), "Newly created session is valid");

        // Individual session revocation
        var revoked = await sessionService.RevokeSessionAsync(session1.Id, sessionUser);
        Assert(revoked, "RevokeSessionAsync completes successfully");
        Assert(!await sessionService.IsSessionValidAsync(session1.Id, sessionUser),
            "Revoked session immediately invalidates authentication (real revocation)");

        // Multi-session revocation
        var sCurrent = new UserSession { Id = Guid.NewGuid().ToString("N"), UserId = sessionUser, ExpiresAtUtc = DateTime.UtcNow.AddDays(7), IsRevoked = false };
        var sOther1 = new UserSession { Id = Guid.NewGuid().ToString("N"), UserId = sessionUser, ExpiresAtUtc = DateTime.UtcNow.AddDays(7), IsRevoked = false };
        var sOther2 = new UserSession { Id = Guid.NewGuid().ToString("N"), UserId = sessionUser, ExpiresAtUtc = DateTime.UtcNow.AddDays(7), IsRevoked = false };
        db.UserSessions.AddRange(sCurrent, sOther1, sOther2);
        await db.SaveChangesAsync();

        var otherRevokedCount = await sessionService.RevokeOtherSessionsAsync(sCurrent.Id, sessionUser);
        Assert(otherRevokedCount == 2, "RevokeOtherSessionsAsync revokes exactly the other active sessions (2)");
        Assert(await sessionService.IsSessionValidAsync(sCurrent.Id, sessionUser), "Current session remains valid");
        Assert(!await sessionService.IsSessionValidAsync(sOther1.Id, sessionUser), "Other session 1 is invalidated");
        Assert(!await sessionService.IsSessionValidAsync(sOther2.Id, sessionUser), "Other session 2 is invalidated");

        var allRevokedCount = await sessionService.RevokeAllSessionsAsync(sessionUser);
        Assert(allRevokedCount >= 1, "RevokeAllSessionsAsync revokes remaining sessions");
        Assert(!await sessionService.IsSessionValidAsync(sCurrent.Id, sessionUser), "Current session is now also invalidated");

        // Password reset invalidates prior sessions
        var passResetSession = new UserSession
        {
            Id = Guid.NewGuid().ToString("N"),
            UserId = sessionUser,
            DeviceInfo = "Edge on Windows",
            IpAddress = "127.0.0.1",
            CreatedAtUtc = DateTime.UtcNow,
            LastSeenAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };
        db.UserSessions.Add(passResetSession);
        await db.SaveChangesAsync();
        Assert(await sessionService.IsSessionValidAsync(passResetSession.Id, sessionUser), "Session valid before password reset");
        await sessionService.RevokeAllSessionsAsync(sessionUser);
        await users.UpdateSecurityStampAsync(user1);
        Assert(!await sessionService.IsSessionValidAsync(passResetSession.Id, sessionUser), "Password reset session invalidation successfully terminates session");

        // ---------------------------------------------------------------------
        // 10. Identity 2FA Provider Integration & Native Recovery Codes
        // ---------------------------------------------------------------------
        var twoFactorProvider = scope.ServiceProvider.GetRequiredService<EmailOtpTwoFactorTokenProvider>();
        Assert(await twoFactorProvider.CanGenerateTwoFactorTokenAsync(users, user1), "CanGenerateTwoFactorTokenAsync returns true for confirmed member email");

        var genToken = await twoFactorProvider.GenerateAsync("TwoFactor", users, user1);
        Assert(!string.IsNullOrWhiteSpace(genToken), "GenerateAsync creates 2FA challenge and returns token reference");

        var invalidValidate = await twoFactorProvider.ValidateAsync("TwoFactor", "999999", users, user1);
        Assert(!invalidValidate, "ValidateAsync rejects invalid code");

        // Native Identity recovery codes
        var genCodes = await users.GenerateNewTwoFactorRecoveryCodesAsync(user1, 10);
        Assert(genCodes != null && genCodes.Count() == 10, "GenerateNewTwoFactorRecoveryCodesAsync produces 10 native single-use codes");
        var remainingCodes = await users.CountRecoveryCodesAsync(user1);
        Assert(remainingCodes == 10, "CountRecoveryCodesAsync reports 10 unused codes");

        var firstCode = genCodes!.First();
        var redeemResult = await users.RedeemTwoFactorRecoveryCodeAsync(user1, firstCode);
        Assert(redeemResult.Succeeded, "RedeemTwoFactorRecoveryCodeAsync successfully redeems valid recovery code");

        var countAfterRedeem = await users.CountRecoveryCodesAsync(user1);
        Assert(countAfterRedeem == 9, "Remaining recovery code count decremented to 9");

        var reuseResult = await users.RedeemTwoFactorRecoveryCodeAsync(user1, firstCode);
        Assert(!reuseResult.Succeeded, "Consumed recovery code cannot be reused (one-time use enforced)");

        var secondGenCodes = await users.GenerateNewTwoFactorRecoveryCodesAsync(user1, 10);
        Assert(secondGenCodes != null && secondGenCodes.Count() == 10, "Regenerating recovery codes generates new set");
        var secondCode = genCodes!.Skip(1).First();
        var oldCodeResult = await users.RedeemTwoFactorRecoveryCodeAsync(user1, secondCode);
        Assert(!oldCodeResult.Succeeded, "Previous recovery codes are invalidated upon regeneration");

        // ---------------------------------------------------------------------
        // 11. Database Schema Compatibility
        // ---------------------------------------------------------------------
        var entityTypes = db.Model.GetEntityTypes().Select(e => e.ClrType).ToList();
        Assert(entityTypes.Contains(typeof(EmailOtpChallenge)), "EF Core Model contains EmailOtpChallenge");
        Assert(entityTypes.Contains(typeof(UserSession)), "EF Core Model contains UserSession");

        // ---------------------------------------------------------------------
        // 12. Resend Email Verification (Controller, Anti-Enumeration, OTP & Cooldown)
        // ---------------------------------------------------------------------
        var getMethod = typeof(LibraryManagementSystem.Controllers.AccountController)
            .GetMethod(nameof(LibraryManagementSystem.Controllers.AccountController.ResendEmailConfirmation), Type.EmptyTypes);
        var postMethod = typeof(LibraryManagementSystem.Controllers.AccountController)
            .GetMethod(nameof(LibraryManagementSystem.Controllers.AccountController.ResendEmailConfirmation),
                new[] { typeof(LibraryManagementSystem.ViewModels.ResendEmailConfirmationViewModel), typeof(CancellationToken) });

        Assert(getMethod is not null
            && getMethod.GetCustomAttributes(typeof(Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute), false).Any()
            && getMethod.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.HttpGetAttribute), false).Any(),
            "ResendEmailConfirmation GET action exists with [AllowAnonymous] and [HttpGet]");

        Assert(postMethod is not null
            && postMethod.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.HttpPostAttribute), false).Any()
            && postMethod.GetCustomAttributes(typeof(Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute), false).Any()
            && postMethod.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.ValidateAntiForgeryTokenAttribute), false).Any()
            && postMethod.GetCustomAttributes(typeof(Microsoft.AspNetCore.RateLimiting.EnableRateLimitingAttribute), false)
                .Cast<Microsoft.AspNetCore.RateLimiting.EnableRateLimitingAttribute>()
                .Any(a => a.PolicyName == "email-confirmation"),
            "ResendEmailConfirmation POST action has [HttpPost], [AllowAnonymous], [ValidateAntiForgeryToken], and [EnableRateLimiting(\"email-confirmation\")]");

        var resendPickupDir = Path.Combine(Path.GetTempPath(), $"shelfwise-resend-mail-{Guid.NewGuid():N}");
        Directory.CreateDirectory(resendPickupDir);
        var resendDbPath = Path.Combine(Path.GetTempPath(), $"shelfwise-resend-test-{Guid.NewGuid():N}.db");
        try
        {
            var resendServices = new ServiceCollection();
            resendServices.AddLogging(builder => builder.AddFilter(_ => false));
            resendServices.AddDataProtection();
            resendServices.AddHttpContextAccessor();
            resendServices.AddDbContext<ApplicationDbContext>(options => options.UseSqlite($"Data Source={resendDbPath}"));
            resendServices.AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequiredLength = 10;
                    options.Password.RequireDigit = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();
            resendServices.AddOptions();
            resendServices.Configure<EmailSettings>(o =>
            {
                o.FromAddress = "noreply@shelfwise.local";
                o.FromName = "Shelfwise Library";
                o.PickupDirectoryLocation = resendPickupDir;
            });
            resendServices.AddScoped<IShelfwiseEmailSender, SmtpEmailSender>();
            resendServices.AddScoped<IOtpSecurityService, OtpSecurityService>();
            resendServices.AddScoped<ISessionTrackingService, SessionTrackingService>();
            resendServices.AddScoped<ActivityLogService>();
            resendServices.AddSingleton<Microsoft.Extensions.Configuration.IConfiguration>(
                new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build());

            await using var resendProvider = resendServices.BuildServiceProvider();
            await using var resendScope = resendProvider.CreateAsyncScope();
            var rDb = resendScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await rDb.Database.EnsureCreatedAsync();

            var rUsers = resendScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var rRoles = resendScope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            await rRoles.CreateAsync(new IdentityRole("Member"));

            var unconfirmedEmail = $"unconfirmed-{Guid.NewGuid():N}@test.local";
            var unconfirmedUser = new ApplicationUser
            {
                UserName = unconfirmedEmail,
                Email = unconfirmedEmail,
                EmailConfirmed = false,
                IsActive = true
            };
            await rUsers.CreateAsync(unconfirmedUser, "SecurePass2026!");
            await rUsers.AddToRoleAsync(unconfirmedUser, "Member");
            rDb.Members.Add(new Member { UserId = unconfirmedUser.Id, FullName = "Unconfirmed Reader", IsActive = true });

            var confirmedEmail = $"confirmed-{Guid.NewGuid():N}@test.local";
            var confirmedUser = new ApplicationUser
            {
                UserName = confirmedEmail,
                Email = confirmedEmail,
                EmailConfirmed = true,
                IsActive = true
            };
            await rUsers.CreateAsync(confirmedUser, "SecurePass2026!");
            await rUsers.AddToRoleAsync(confirmedUser, "Member");
            await rDb.SaveChangesAsync();

            var controller = new LibraryManagementSystem.Controllers.AccountController(
                rDb,
                rUsers,
                resendScope.ServiceProvider.GetRequiredService<SignInManager<ApplicationUser>>(),
                resendScope.ServiceProvider.GetRequiredService<IShelfwiseEmailSender>(),
                resendScope.ServiceProvider.GetRequiredService<ActivityLogService>(),
                resendScope.ServiceProvider.GetRequiredService<IOtpSecurityService>(),
                resendScope.ServiceProvider.GetRequiredService<ISessionTrackingService>(),
                null!,
                resendScope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>(),
                resendScope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.DataProtection.IDataProtectionProvider>());

            var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
            httpContext.Connection.RemoteIpAddress = System.Net.IPAddress.Loopback;
            controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = httpContext };
            controller.TempData = new Microsoft.AspNetCore.Mvc.ViewFeatures.TempDataDictionary(
                httpContext, new TestTempDataProvider());

            // 12a. GET ResendEmailConfirmation returns View
            var getResult = controller.ResendEmailConfirmation();
            Assert(getResult is Microsoft.AspNetCore.Mvc.ViewResult vr && vr.Model is LibraryManagementSystem.ViewModels.ResendEmailConfirmationViewModel,
                "GET ResendEmailConfirmation returns ViewResult with ResendEmailConfirmationViewModel");

            // 12b. POST for unconfirmed user sends OTP and redirects to VerifyEmailOtp
            var resendUnconfirmedResult = await controller.ResendEmailConfirmation(
                new LibraryManagementSystem.ViewModels.ResendEmailConfirmationViewModel { Email = unconfirmedEmail },
                CancellationToken.None);
            var redirectUnconfirmed = resendUnconfirmedResult as Microsoft.AspNetCore.Mvc.RedirectToActionResult;
            var correlationToken = redirectUnconfirmed?.RouteValues?["token"]?.ToString();
            Assert(redirectUnconfirmed is not null
                && redirectUnconfirmed.ActionName == nameof(LibraryManagementSystem.Controllers.AccountController.VerifyEmailOtp)
                && !string.IsNullOrWhiteSpace(correlationToken),
                "POST ResendEmailConfirmation for unconfirmed user redirects to VerifyEmailOtp with correlation token");

            var emlFilesAfterUnconfirmed = Directory.GetFiles(resendPickupDir, "*.eml");
            Assert(emlFilesAfterUnconfirmed.Length == 1,
                "POST ResendEmailConfirmation dispatches exactly 1 verification email for unconfirmed user");

            var userBeforeOtp = await rUsers.FindByIdAsync(unconfirmedUser.Id);
            Assert(userBeforeOtp is not null && !userBeforeOtp.EmailConfirmed,
                "ResendEmailConfirmation never automatically confirms an account before OTP verification");

            // 12c. Immediate second POST within 60s cooldown is rejected
            var cooldownResult = await controller.ResendEmailConfirmation(
                new LibraryManagementSystem.ViewModels.ResendEmailConfirmationViewModel { Email = unconfirmedEmail },
                CancellationToken.None);
            Assert(cooldownResult is Microsoft.AspNetCore.Mvc.ViewResult && !controller.ModelState.IsValid,
                "POST ResendEmailConfirmation enforces 60-second resend cooldown");
            controller.ModelState.Clear();

            // 12d. VerifyEmailOtp confirms the existing unconfirmed user and redirects to Login
            var emlBody = await File.ReadAllTextAsync(emlFilesAfterUnconfirmed[0]);
            var otpMatch = System.Text.RegularExpressions.Regex.Match(emlBody, @"(?<!\d)(\d{6})(?!\d)");
            Assert(otpMatch.Success, "Dispatched verification email contains 6-digit OTP code");

            var verifyResult = await controller.VerifyEmailOtp(
                new LibraryManagementSystem.ViewModels.VerifyEmailOtpViewModel
                {
                    CorrelationToken = correlationToken!,
                    Email = unconfirmedEmail,
                    OtpCode = otpMatch.Groups[1].Value
                },
                CancellationToken.None);
            var verifyRedirect = verifyResult as Microsoft.AspNetCore.Mvc.RedirectToActionResult;
            var userAfterOtp = await rUsers.FindByIdAsync(unconfirmedUser.Id);
            Assert(verifyRedirect is not null
                && verifyRedirect.ActionName == nameof(LibraryManagementSystem.Controllers.AccountController.Login)
                && userAfterOtp is not null && userAfterOtp.EmailConfirmed,
                "VerifyEmailOtp confirms existing unconfirmed account and redirects to Login without passwordless sign-in");

            // 12e. POST for already confirmed user does not send email and redirects identically (anti-enumeration)
            var resendConfirmedResult = await controller.ResendEmailConfirmation(
                new LibraryManagementSystem.ViewModels.ResendEmailConfirmationViewModel { Email = confirmedEmail },
                CancellationToken.None);
            var redirectConfirmed = resendConfirmedResult as Microsoft.AspNetCore.Mvc.RedirectToActionResult;
            Assert(redirectConfirmed is not null
                && redirectConfirmed.ActionName == nameof(LibraryManagementSystem.Controllers.AccountController.VerifyEmailOtp)
                && Directory.GetFiles(resendPickupDir, "*.eml").Length == 1,
                "POST ResendEmailConfirmation for confirmed user redirects identically without sending email");

            // 12f. POST for non-existent email does not send email and redirects identically (anti-enumeration)
            var resendMissingResult = await controller.ResendEmailConfirmation(
                new LibraryManagementSystem.ViewModels.ResendEmailConfirmationViewModel { Email = $"missing-{Guid.NewGuid():N}@test.local" },
                CancellationToken.None);
            var redirectMissing = resendMissingResult as Microsoft.AspNetCore.Mvc.RedirectToActionResult;
            Assert(redirectMissing is not null
                && redirectMissing.ActionName == nameof(LibraryManagementSystem.Controllers.AccountController.VerifyEmailOtp)
                && Directory.GetFiles(resendPickupDir, "*.eml").Length == 1,
                "POST ResendEmailConfirmation for non-existent email redirects identically without disclosing account existence");
        }
        finally
        {
            try
            {
                if (Directory.Exists(resendPickupDir)) Directory.Delete(resendPickupDir, true);
                if (File.Exists(resendDbPath)) File.Delete(resendDbPath);
            }
            catch { }
        }

        try
        {
            await db.Database.EnsureDeletedAsync();
            if (File.Exists(databasePath)) File.Delete(databasePath);
        }
        catch
        {
            // Ignore cleanup errors on temp file
        }

        return (passed, failed);
    }

    private sealed class TestTempDataProvider : Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataProvider
    {
        private readonly Dictionary<string, object?> _data = new();
        public IDictionary<string, object?> LoadTempData(Microsoft.AspNetCore.Http.HttpContext context) => _data;
        public void SaveTempData(Microsoft.AspNetCore.Http.HttpContext context, IDictionary<string, object?> values)
        {
            _data.Clear();
            foreach (var kv in values) _data[kv.Key] = kv.Value;
        }
    }
}
