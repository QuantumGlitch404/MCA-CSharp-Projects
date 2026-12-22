using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LibraryManagementSystem.Tests;

public static class SmtpDeliveryTests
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
        Console.WriteLine("  SMTP DELIVERY & REAL TEST MAILBOX VERIFICATION  ");
        Console.WriteLine("--------------------------------------------------");

        var databasePath = Path.Combine(Path.GetTempPath(), $"shelfwise-smtp-test-{Guid.NewGuid():N}.db");
        var tempMailboxDir = Path.Combine(Path.GetTempPath(), $"shelfwise-mailbox-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempMailboxDir);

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
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IOtpSecurityService, OtpSecurityService>();
        services.AddScoped<ISessionTrackingService, SessionTrackingService>();

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var otpService = scope.ServiceProvider.GetRequiredService<IOtpSecurityService>();

        // ---------------------------------------------------------------------
        // 1. Real In-Process SMTP Server Test
        // ---------------------------------------------------------------------
        var receivedMails = new List<string>();
        var smtpListener = new TcpListener(IPAddress.Loopback, 0);
        smtpListener.Start();
        var smtpPort = ((IPEndPoint)smtpListener.LocalEndpoint).Port;

        var serverCts = new CancellationTokenSource();
        var serverTask = Task.Run(async () =>
        {
            while (!serverCts.Token.IsCancellationRequested)
            {
                try
                {
                    using var tcpClient = await smtpListener.AcceptTcpClientAsync(serverCts.Token);
                    using var stream = tcpClient.GetStream();
                    using var reader = new StreamReader(stream, Encoding.ASCII);
                    using var writer = new StreamWriter(stream, Encoding.ASCII) { AutoFlush = true };

                    await writer.WriteLineAsync("220 Shelfwise Test SMTP Server Ready");
                    var inData = false;
                    var dataBuffer = new StringBuilder();

                    string? line;
                    while ((line = await reader.ReadLineAsync(serverCts.Token)) != null)
                    {
                        if (inData)
                        {
                            if (line == ".")
                            {
                                inData = false;
                                lock (receivedMails)
                                {
                                    receivedMails.Add(dataBuffer.ToString());
                                }
                                await writer.WriteLineAsync("250 OK: message accepted for delivery");
                            }
                            else
                            {
                                dataBuffer.AppendLine(line);
                            }
                        }
                        else if (line.StartsWith("EHLO", StringComparison.OrdinalIgnoreCase) || line.StartsWith("HELO", StringComparison.OrdinalIgnoreCase))
                        {
                            await writer.WriteLineAsync("250-localhost\r\n250 OK");
                        }
                        else if (line.StartsWith("MAIL FROM:", StringComparison.OrdinalIgnoreCase))
                        {
                            await writer.WriteLineAsync("250 OK");
                        }
                        else if (line.StartsWith("RCPT TO:", StringComparison.OrdinalIgnoreCase))
                        {
                            await writer.WriteLineAsync("250 OK");
                        }
                        else if (line.StartsWith("DATA", StringComparison.OrdinalIgnoreCase))
                        {
                            inData = true;
                            dataBuffer.Clear();
                            await writer.WriteLineAsync("354 Start mail input; end with <CRLF>.<CRLF>");
                        }
                        else if (line.StartsWith("QUIT", StringComparison.OrdinalIgnoreCase))
                        {
                            await writer.WriteLineAsync("221 Bye");
                            break;
                        }
                        else
                        {
                            await writer.WriteLineAsync("250 OK");
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch
                {
                    // Ignore client disconnection
                }
            }
        }, serverCts.Token);

        try
        {
            // Configure SmtpEmailSender connected to our real local test SMTP server
            var networkSettings = Options.Create(new EmailSettings
            {
                SmtpHost = "127.0.0.1",
                SmtpPort = smtpPort,
                EnableSsl = false,
                FromAddress = "noreply@shelfwise.local",
                FromName = "Shelfwise Library Archive"
            });
            var loggerFactory = LoggerFactory.Create(b => b.AddFilter(_ => false));
            var networkSender = new SmtpEmailSender(networkSettings, loggerFactory.CreateLogger<SmtpEmailSender>());

            Assert(networkSender.IsConfigured, "SmtpEmailSender reports IsConfigured=true for valid host and from address");

            // Seed user for password reset
            var testEmail = $"reader-{Guid.NewGuid():N}@shelfwise.test";
            var user = new ApplicationUser
            {
                UserName = testEmail,
                Email = testEmail,
                EmailConfirmed = true,
                IsActive = true
            };
            var createRes = await users.CreateAsync(user, "InitialPass@123!");
            Assert(createRes.Succeeded, "Test reader account provisioned");

            // 1. Generate OTP challenge
            var challenge = await otpService.CreateChallengeAsync(testEmail, OtpPurpose.PasswordRecovery, user.Id);
            Assert(challenge.Succeeded, "1. Recovery OTP challenge generated");
            Assert(!string.IsNullOrEmpty(challenge.PlaintextOtpForSending), "1. Plaintext OTP available for dispatch");

            // 2. Challenge saved to database
            var savedChallenge = await db.EmailOtpChallenges.FirstOrDefaultAsync(c => c.CorrelationToken == challenge.CorrelationToken);
            Assert(savedChallenge != null && !savedChallenge.IsConsumed, "2. Challenge saved to database in unconsumed state");

            // 3. Email sender invoked
            var sendResult = await networkSender.SendPasswordResetOtpAsync(
                testEmail,
                "Test Reader",
                challenge.PlaintextOtpForSending!,
                challenge.CorrelationToken);
            Assert(sendResult.AcceptedByProvider, "3. Email sender invoked and accepted by real SMTP server");

            // 4. SMTP server accepts the message
            Assert(sendResult.DiagnosticMessage?.Contains("Accepted by SmtpServer") == true, "4. SMTP server accepted the message");

            // 5. Actual email received in the test mailbox
            // Wait briefly for server buffer flush
            for (var i = 0; i < 20 && receivedMails.Count == 0; i++) await Task.Delay(50);
            Assert(receivedMails.Count > 0, "5. Actual email received in the test mailbox");

            var rawEmail = receivedMails.Last();
            Assert(rawEmail.Contains("Shelfwise"), "5. Email contains Shelfwise branding");
            Assert(rawEmail.Contains("Reset your account password"), "5. Email contains password reset template heading");

            // Extract 6-digit OTP from received HTML
            var match = Regex.Match(rawEmail, @"\b([0-9]{6})\b");
            Assert(match.Success, "6. Six-digit OTP extracted from received email payload");
            var extractedOtp = match.Groups[1].Value;
            Assert(extractedOtp == challenge.PlaintextOtpForSending, "6. Extracted OTP matches generated secret code");

            // 7. OTP entered and verified
            var verifyResult = await otpService.VerifyOtpAsync(challenge.CorrelationToken!, extractedOtp);
            Assert(verifyResult.Succeeded, "7. OTP successfully verified");
            Assert(verifyResult.Challenge!.IsConsumed, "7. OTP marked consumed upon verification");

            // 8. Password reset completed
            var resetToken = await users.GeneratePasswordResetTokenAsync(user);
            var resetResult = await users.ResetPasswordAsync(user, resetToken, "BrandNewPassword@2026!");
            Assert(resetResult.Succeeded, "8. Password reset completed successfully with Identity");

            var loginCheck = await users.CheckPasswordAsync(user, "BrandNewPassword@2026!");
            Assert(loginCheck, "8. New password verified via Identity CheckPasswordAsync");

            // ---------------------------------------------------------------------
            // 2. Resend, Expiry, and Invalid OTP Checks
            // ---------------------------------------------------------------------
            // Invalid OTP check
            var challenge2 = await otpService.CreateChallengeAsync(testEmail, OtpPurpose.PasswordRecovery, user.Id);
            var wrongVerify = await otpService.VerifyOtpAsync(challenge2.CorrelationToken!, "000000");
            Assert(!wrongVerify.Succeeded, "Incorrect 6-digit OTP is rejected");

            // Resend rejected within 60s cooldown
            var cooldownResend = await otpService.ResendOtpAsync(challenge2.CorrelationToken!);
            Assert(!cooldownResend.Succeeded && cooldownResend.CooldownSecondsRemaining > 0,
                "Resend rejected within 60-second cooldown period");

            // Fast-forward cooldown and test resend delivery
            var tracked2 = await db.EmailOtpChallenges.FirstAsync(c => c.CorrelationToken == challenge2.CorrelationToken);
            tracked2.LastSentAtUtc = DateTime.UtcNow.AddSeconds(-70);
            await db.SaveChangesAsync();

            var freshResend = await otpService.ResendOtpAsync(challenge2.CorrelationToken!);
            Assert(freshResend.Succeeded, "Resend accepted after cooldown expires");

            var resendDelivery = await networkSender.SendPasswordResetOtpAsync(
                testEmail, "Test Reader", freshResend.PlaintextOtpForSending!, challenge2.CorrelationToken);
            Assert(resendDelivery.AcceptedByProvider, "Resent OTP successfully accepted by SMTP server");

            // Lockout after 5 failed attempts
            for (var i = 0; i < 4; i++)
            {
                await otpService.VerifyOtpAsync(challenge2.CorrelationToken!, "000000");
            }
            var lockoutResult = await otpService.VerifyOtpAsync(challenge2.CorrelationToken!, "000000");
            Assert(!lockoutResult.Succeeded && lockoutResult.MaxAttemptsExceeded,
                "Challenge locked and invalidated after 5 consecutive failed attempts");

            // Expired OTP rejection
            var challenge3 = await otpService.CreateChallengeAsync(testEmail, OtpPurpose.PasswordRecovery, user.Id);
            var tracked3 = await db.EmailOtpChallenges.FirstAsync(c => c.CorrelationToken == challenge3.CorrelationToken);
            tracked3.ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-1);
            await db.SaveChangesAsync();

            var expiredVerify = await otpService.VerifyOtpAsync(challenge3.CorrelationToken!, challenge3.PlaintextOtpForSending!);
            Assert(!expiredVerify.Succeeded, "Expired OTP code is strictly rejected");
        }
        finally
        {
            serverCts.Cancel();
            try { smtpListener.Stop(); } catch { }
            try { await serverTask; } catch { }
        }

        // ---------------------------------------------------------------------
        // 3. Local Test Mailbox (Pickup Directory) Verification
        // ---------------------------------------------------------------------
        var pickupSettings = Options.Create(new EmailSettings
        {
            PickupDirectoryLocation = tempMailboxDir,
            FromAddress = "noreply@shelfwise.local",
            FromName = "Shelfwise Library Pickup Mailbox"
        });
        var loggerFactory2 = LoggerFactory.Create(b => b.AddFilter(_ => false));
        var pickupSender = new SmtpEmailSender(pickupSettings, loggerFactory2.CreateLogger<SmtpEmailSender>());

        Assert(pickupSender.IsConfigured, "SmtpEmailSender is configured for pickup test mailbox");

        var pickupEmail = $"pickup-{Guid.NewGuid():N}@shelfwise.test";
        var pickupChallenge = await otpService.CreateChallengeAsync(pickupEmail, OtpPurpose.Registration);
        var pickupDelivery = await pickupSender.SendRegistrationOtpAsync(
            pickupEmail, "Pickup Reader", pickupChallenge.PlaintextOtpForSending!, pickupChallenge.CorrelationToken);

        Assert(pickupDelivery.AcceptedByProvider, "Email delivery to local pickup mailbox accepted");

        var writtenFiles = Directory.GetFiles(tempMailboxDir, "*.eml");
        Assert(writtenFiles.Length > 0, "Actual .eml file received and stored in test mailbox directory");

        var writtenContent = await File.ReadAllTextAsync(writtenFiles[0]);
        Assert(writtenContent.Contains("Verify your reader account"), "Test mailbox .eml contains registration template");
        Assert(writtenContent.Contains(pickupChallenge.PlaintextOtpForSending!), "Test mailbox .eml contains exact OTP secret code");

        // ---------------------------------------------------------------------
        // 4. Unconfigured / Delivery Failure Safety Check
        // ---------------------------------------------------------------------
        var unconfiguredSettings = Options.Create(new EmailSettings
        {
            SmtpHost = "",
            PickupDirectoryLocation = null,
            FromAddress = ""
        });
        var unconfiguredSender = new SmtpEmailSender(unconfiguredSettings, loggerFactory2.CreateLogger<SmtpEmailSender>());
        Assert(!unconfiguredSender.IsConfigured, "SmtpEmailSender reports IsConfigured=false when settings are missing");

        var failedDelivery = await unconfiguredSender.SendPasswordResetOtpAsync(
            "nobody@shelfwise.test", "Nobody", "123456", "corr-test");
        Assert(!failedDelivery.AcceptedByProvider, "Delivery rejected safely without exception when SMTP is unconfigured");
        Assert(failedDelivery.FailureReason != null, "Diagnostic failure reason populated on delivery rejection");

        // Cleanup temp test files
        try
        {
            await db.Database.EnsureDeletedAsync();
            if (File.Exists(databasePath)) File.Delete(databasePath);
            if (Directory.Exists(tempMailboxDir)) Directory.Delete(tempMailboxDir, true);
        }
        catch { }

        return (passed, failed);
    }
}
