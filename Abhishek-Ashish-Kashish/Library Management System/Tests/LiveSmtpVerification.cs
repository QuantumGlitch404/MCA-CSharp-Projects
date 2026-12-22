using LibraryManagementSystem.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LibraryManagementSystem.Tests;

public static class LiveSmtpVerification
{
    public static async Task<bool> RunAsync(IServiceCollection services, IConfiguration configuration)
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("     LIVE SMTP CREDENTIAL & TRANSMISSION TEST     ");
        Console.WriteLine("==================================================");

        var sp = services.BuildServiceProvider();
        var emailOptions = sp.GetRequiredService<IOptions<EmailSettings>>().Value;
        var emailSender = sp.GetRequiredService<IShelfwiseEmailSender>();

        // Safe Diagnostics (Never print password)
        var host = emailOptions.SmtpHost;
        var port = emailOptions.SmtpPort;
        var ssl = emailOptions.EnableSsl;
        var username = emailOptions.Username;
        var hasPassword = !string.IsNullOrWhiteSpace(emailOptions.Password);
        var fromAddress = emailOptions.FromAddress;

        Console.WriteLine($"[Config] SMTP Host      : {(string.IsNullOrWhiteSpace(host) ? "<NOT CONFIGURED>" : host)}");
        Console.WriteLine($"[Config] SMTP Port      : {port}");
        Console.WriteLine($"[Config] SSL/STARTTLS   : {ssl}");
        Console.WriteLine($"[Config] SMTP Username  : {(string.IsNullOrWhiteSpace(username) ? "<NOT CONFIGURED>" : MaskEmail(username))}");
        Console.WriteLine($"[Config] Password Set   : {(hasPassword ? "Yes (Protected)" : "No")}");
        Console.WriteLine($"[Config] Sender Address : {(string.IsNullOrWhiteSpace(fromAddress) ? "<NOT CONFIGURED>" : fromAddress)}");
        Console.WriteLine($"[Config] Sender Name    : {emailOptions.FromName}");
        Console.WriteLine($"[Config] IsConfigured   : {emailSender.IsConfigured}");

        if (string.IsNullOrWhiteSpace(host))
        {
            Console.WriteLine("[FAIL] SMTP Host is missing from configuration.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(username) || !hasPassword)
        {
            Console.WriteLine("[FAIL] SMTP Username or Password is missing from configuration.");
            return false;
        }

        var recipient = username; // Send test email to configured test mailbox
        Console.WriteLine($"[Dispatch] Sending real test email via {host}:{port} to {MaskEmail(recipient)}...");

        var testOtp = new Random().Next(100000, 999999).ToString();
        var correlationId = $"live-test-{Guid.NewGuid():N}";

        try
        {
            var result = await emailSender.SendPasswordResetOtpAsync(
                recipient,
                "Library Reader",
                testOtp,
                correlationId,
                CancellationToken.None);

            if (result.AcceptedByProvider)
            {
                Console.WriteLine("[PASS] SMTP server accepted the message!");
                Console.WriteLine($"[PASS] Diagnostic Details: {result.DiagnosticMessage}");
                Console.WriteLine($"[PASS] Correlation ID: {result.CorrelationId}");
                Console.WriteLine($"[PASS] Timestamp (UTC): {result.TimestampUtc:O}");
                Console.WriteLine("==================================================");
                Console.WriteLine("       LIVE SMTP TEST COMPLETED: SUCCESS          ");
                Console.WriteLine("==================================================");
                return true;
            }
            else
            {
                Console.WriteLine($"[FAIL] SMTP delivery rejected: {result.FailureReason}");
                Console.WriteLine($"[FAIL] Safe Diagnostic Message: {result.DiagnosticMessage}");
                Console.WriteLine("==================================================");
                Console.WriteLine("         LIVE SMTP TEST RESULT: FAILED            ");
                Console.WriteLine("==================================================");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[FAIL] Exception during live SMTP dispatch: {ex.GetType().Name} - {ex.Message}");
            return false;
        }
    }

    private static string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2 || parts[0].Length <= 2) return "***@***.***";
        return $"{parts[0][0]}***{parts[0][^1]}@{parts[1]}";
    }
}
