using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace LibraryManagementSystem.Services;

public sealed class SmtpConfig
{
    public string? Host { get; set; }
    public int? Port { get; set; }
    public bool? EnableSsl { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
}

public sealed class EmailSettings
{
    private string? _smtpHost;
    private int? _smtpPort;
    private bool? _enableSsl;
    private string? _username;
    private string? _password;
    private string? _fromAddress;

    public SmtpConfig? Smtp { get; set; }

    public string? SmtpHost
    {
        get => !string.IsNullOrWhiteSpace(_smtpHost) ? _smtpHost : Smtp?.Host;
        set => _smtpHost = value;
    }

    public int SmtpPort
    {
        get => _smtpPort ?? Smtp?.Port ?? 587;
        set => _smtpPort = value;
    }

    public bool EnableSsl
    {
        get => _enableSsl ?? Smtp?.EnableSsl ?? true;
        set => _enableSsl = value;
    }

    public string? Username
    {
        get => !string.IsNullOrWhiteSpace(_username) ? _username : Smtp?.Username;
        set => _username = value;
    }

    public string? Password
    {
        get => !string.IsNullOrWhiteSpace(_password) ? _password : Smtp?.Password;
        set => _password = value;
    }

    public string? FromAddress
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_fromAddress) && !_fromAddress.EndsWith("@shelfwise.local", StringComparison.OrdinalIgnoreCase))
            {
                return _fromAddress;
            }
            if (!string.IsNullOrWhiteSpace(Username) && Username.Contains('@'))
            {
                return Username;
            }
            return _fromAddress ?? "noreply@shelfwise.local";
        }
        set => _fromAddress = value;
    }

    public string FromName { get; set; } = "Shelfwise Library";
    public string? BrevoApiKey { get; set; }
    public string? PublicBaseUrl { get; set; }
    public string? PickupDirectoryLocation { get; set; }
    public int ResetTokenLifetimeMinutes { get; set; } = 60;
    public int ConfirmationTokenLifetimeHours { get; set; } = 24;
}

public sealed record EmailSendResult(
    bool AcceptedByProvider,
    string? FailureReason = null,
    string? CorrelationId = null,
    DateTime? TimestampUtc = null,
    string? DiagnosticMessage = null);

public interface IShelfwiseEmailSender
{
    bool IsConfigured { get; }

    Task<EmailSendResult> SendRegistrationOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendRegistrationOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendPasswordResetOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendPasswordResetOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendTwoFactorOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendTwoFactorOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendEmailChangeOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendEmailChangeOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendPasswordResetLinkAsync(
        string recipient,
        string displayName,
        string resetUrl,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendPasswordResetLinkAsync(
        string recipient,
        string displayName,
        string resetUrl,
        string? correlationId,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendEmailConfirmationLinkAsync(
        string recipient,
        string displayName,
        string confirmationUrl,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendEmailConfirmationLinkAsync(
        string recipient,
        string displayName,
        string confirmationUrl,
        string? correlationId,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendSecurityNotificationAsync(
        string recipient,
        string displayName,
        string subject,
        string message,
        CancellationToken cancellationToken = default);

    Task<EmailSendResult> SendSecurityNotificationAsync(
        string recipient,
        string displayName,
        string subject,
        string message,
        string? correlationId,
        CancellationToken cancellationToken = default);
}

public sealed class SmtpEmailSender(IOptions<EmailSettings> options, ILogger<SmtpEmailSender> logger)
    : IShelfwiseEmailSender
{
    private readonly EmailSettings settings = options.Value;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(settings.FromAddress) &&
        (!string.IsNullOrWhiteSpace(settings.SmtpHost) || !string.IsNullOrWhiteSpace(settings.PickupDirectoryLocation));

    public Task<EmailSendResult> SendRegistrationOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default) =>
        SendRegistrationOtpAsync(recipient, displayName, otpCode, null, cancellationToken);

    public async Task<EmailSendResult> SendRegistrationOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, _) = ShelfwiseEmailTemplates.BuildRegistrationOtp(displayName, otpCode);
        return await SendHtmlEmailAsync(recipient, subject, html, correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendPasswordResetOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default) =>
        SendPasswordResetOtpAsync(recipient, displayName, otpCode, null, cancellationToken);

    public async Task<EmailSendResult> SendPasswordResetOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, _) = ShelfwiseEmailTemplates.BuildPasswordResetOtp(displayName, otpCode);
        return await SendHtmlEmailAsync(recipient, subject, html, correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendTwoFactorOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default) =>
        SendTwoFactorOtpAsync(recipient, displayName, otpCode, null, cancellationToken);

    public async Task<EmailSendResult> SendTwoFactorOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, _) = ShelfwiseEmailTemplates.BuildTwoFactorOtp(displayName, otpCode);
        return await SendHtmlEmailAsync(recipient, subject, html, correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendEmailChangeOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default) =>
        SendEmailChangeOtpAsync(recipient, displayName, otpCode, null, cancellationToken);

    public async Task<EmailSendResult> SendEmailChangeOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, _) = ShelfwiseEmailTemplates.BuildEmailChangeOtp(displayName, otpCode);
        return await SendHtmlEmailAsync(recipient, subject, html, correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendPasswordResetLinkAsync(
        string recipient,
        string displayName,
        string resetUrl,
        CancellationToken cancellationToken = default) =>
        SendPasswordResetLinkAsync(recipient, displayName, resetUrl, null, cancellationToken);

    public async Task<EmailSendResult> SendPasswordResetLinkAsync(
        string recipient,
        string displayName,
        string resetUrl,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, _) = ShelfwiseEmailTemplates.BuildPasswordResetLink(displayName, resetUrl);
        return await SendHtmlEmailAsync(recipient, subject, html, correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendEmailConfirmationLinkAsync(
        string recipient,
        string displayName,
        string confirmationUrl,
        CancellationToken cancellationToken = default) =>
        SendEmailConfirmationLinkAsync(recipient, displayName, confirmationUrl, null, cancellationToken);

    public async Task<EmailSendResult> SendEmailConfirmationLinkAsync(
        string recipient,
        string displayName,
        string confirmationUrl,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, _) = ShelfwiseEmailTemplates.BuildEmailConfirmationLink(displayName, confirmationUrl);
        return await SendHtmlEmailAsync(recipient, subject, html, correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendSecurityNotificationAsync(
        string recipient,
        string displayName,
        string subject,
        string message,
        CancellationToken cancellationToken = default) =>
        SendSecurityNotificationAsync(recipient, displayName, subject, message, null, cancellationToken);

    public async Task<EmailSendResult> SendSecurityNotificationAsync(
        string recipient,
        string displayName,
        string subject,
        string message,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (_, html, _) = ShelfwiseEmailTemplates.BuildSecurityNotification(displayName, subject, message);
        return await SendHtmlEmailAsync(recipient, subject, html, correlationId, cancellationToken);
    }

    private async Task<EmailSendResult> SendHtmlEmailAsync(
        string recipient,
        string subject,
        string htmlBody,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        var maskedRecipient = MaskEmail(recipient);
        var timestamp = DateTime.UtcNow;

        logger.LogInformation(
            "[EmailDispatch] Started: Recipient={RecipientMasked}, Subject={Subject}, CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
            maskedRecipient, subject, correlationId ?? "none", timestamp);

        if (!IsConfigured)
        {
            logger.LogWarning(
                "[EmailDispatch] Rejected: SMTP is not configured. Missing SmtpHost and PickupDirectoryLocation. CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
                correlationId ?? "none", timestamp);

            return new EmailSendResult(false, "SMTP delivery is not configured on this server.", correlationId, timestamp, "Missing SmtpHost");
        }

        try
        {
            var senderAddress = !string.IsNullOrWhiteSpace(settings.FromAddress)
                ? settings.FromAddress
                : (!string.IsNullOrWhiteSpace(settings.Username) && settings.Username.Contains('@') ? settings.Username : "noreply@shelfwise.local");

            using var message = new MailMessage
            {
                From = new MailAddress(senderAddress, settings.FromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            message.To.Add(new MailAddress(recipient));

            bool useNetworkSmtp = !string.IsNullOrWhiteSpace(settings.SmtpHost);

            using SmtpClient client = useNetworkSmtp
                ? new SmtpClient(settings.SmtpHost, settings.SmtpPort)
                {
                    EnableSsl = settings.EnableSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Timeout = 15000 // 15s connection timeout for network SMTP
                }
                : new SmtpClient
                {
                    DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                    PickupDirectoryLocation = EnsureDirectory(settings.PickupDirectoryLocation ?? "App_Data/Mailbox")
                };

            if (client.DeliveryMethod == SmtpDeliveryMethod.Network && !string.IsNullOrWhiteSpace(settings.Username))
            {
                client.Credentials = new NetworkCredential(settings.Username, settings.Password ?? string.Empty);
            }

            await client.SendMailAsync(message, cancellationToken);

            var destination = client.DeliveryMethod == SmtpDeliveryMethod.SpecifiedPickupDirectory
                ? $"PickupDirectory:{client.PickupDirectoryLocation}"
                : $"SmtpServer:{settings.SmtpHost}:{settings.SmtpPort}";

            logger.LogInformation(
                "[EmailDispatch] Accepted: Delivery accepted by {Destination}. Recipient={RecipientMasked}, CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
                destination, maskedRecipient, correlationId ?? "none", DateTime.UtcNow);

            return new EmailSendResult(true, null, correlationId, DateTime.UtcNow, $"Accepted by {destination}");
        }
        catch (SmtpException smtpEx)
        {
            var innerMsg = smtpEx.InnerException != null
                ? $"{smtpEx.InnerException.GetType().Name}: {smtpEx.InnerException.Message}"
                : "None";

            logger.LogError(
                "[EmailDispatch] Rejected: SMTP server error. StatusCode={StatusCode}, ExceptionType={ExceptionType}, SafeMessage={SafeMessage}, Inner={Inner}, Recipient={RecipientMasked}, CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
                smtpEx.StatusCode, smtpEx.GetType().Name, smtpEx.Message, innerMsg, maskedRecipient, correlationId ?? "none", DateTime.UtcNow);

            return new EmailSendResult(false, "The email provider rejected delivery.", correlationId, DateTime.UtcNow, $"{smtpEx.GetType().Name}: {smtpEx.Message} (Inner: {innerMsg})");
        }
        catch (Exception exception)
        {
            logger.LogError(
                "[EmailDispatch] Rejected: Transport failure. ExceptionType={ExceptionType}, SafeMessage={SafeMessage}, Recipient={RecipientMasked}, CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
                exception.GetType().Name, exception.Message, maskedRecipient, correlationId ?? "none", DateTime.UtcNow);

            return new EmailSendResult(false, "An error occurred while connecting to the email service.", correlationId, DateTime.UtcNow, $"{exception.GetType().Name}: {exception.Message}");
        }
    }

    private static string EnsureDirectory(string path)
    {
        var fullPath = Path.IsPathRooted(path) ? path : Path.Combine(Directory.GetCurrentDirectory(), path);
        if (!Directory.Exists(fullPath)) Directory.CreateDirectory(fullPath);
        return fullPath;
    }

    private static string MaskEmail(string email) => ShelfwiseEmailTemplates.MaskEmail(email);
}

internal static class ShelfwiseEmailTemplates
{
    public static (string Subject, string HtmlBody, string TextBody) BuildRegistrationOtp(string displayName, string otpCode)
    {
        const string heading = "Verify your reader account";
        const string desc = "Thank you for applying for a Shelfwise library card. Please use the six-digit verification code below to verify your email address and activate your account.";
        const string footer = "Valid for 5 minutes. If you did not request this code, no account will be activated.";
        return (
            $"{otpCode} is your Shelfwise verification code",
            BuildOtpHtmlTemplate(displayName, heading, desc, otpCode, footer),
            $"Hello {displayName},\n\n{desc}\n\nVerification Code: {otpCode}\n\n{footer}"
        );
    }

    public static (string Subject, string HtmlBody, string TextBody) BuildPasswordResetOtp(string displayName, string otpCode)
    {
        const string heading = "Reset your account password";
        const string desc = "We received a request to recover your Shelfwise library account password. Use the verification code below to proceed.";
        const string footer = "Valid for 5 minutes. If you did not request password recovery, someone may have entered your email by mistake. Your account remains secure.";
        return (
            $"{otpCode} is your Shelfwise password recovery code",
            BuildOtpHtmlTemplate(displayName, heading, desc, otpCode, footer),
            $"Hello {displayName},\n\n{desc}\n\nRecovery Code: {otpCode}\n\n{footer}"
        );
    }

    public static (string Subject, string HtmlBody, string TextBody) BuildTwoFactorOtp(string displayName, string otpCode)
    {
        const string heading = "Two-factor sign-in authentication";
        const string desc = "A sign-in attempt was initiated for your Shelfwise account. Enter the verification code below to complete authentication.";
        const string footer = "Valid for 5 minutes. If you did not attempt to sign in, change your password immediately as someone may know your primary credentials.";
        return (
            $"{otpCode} is your Shelfwise two-factor sign-in code",
            BuildOtpHtmlTemplate(displayName, heading, desc, otpCode, footer),
            $"Hello {displayName},\n\n{desc}\n\nTwo-Factor Code: {otpCode}\n\n{footer}"
        );
    }

    public static (string Subject, string HtmlBody, string TextBody) BuildEmailChangeOtp(string displayName, string otpCode)
    {
        const string heading = "Verify new email address";
        const string desc = "You requested to update the email address linked to your Shelfwise library card. Verify this address with the code below.";
        const string footer = "Valid for 5 minutes. If you did not request this change, ignore this email.";
        return (
            $"{otpCode} is your email change verification code",
            BuildOtpHtmlTemplate(displayName, heading, desc, otpCode, footer),
            $"Hello {displayName},\n\n{desc}\n\nVerification Code: {otpCode}\n\n{footer}"
        );
    }

    public static (string Subject, string HtmlBody, string TextBody) BuildPasswordResetLink(string displayName, string resetUrl) =>
        (
            "Reset your Shelfwise password",
            BuildNoticeHtmlTemplate(
                displayName,
                "Password Reset Link",
                $"Use the link below to reset your Shelfwise password. The link expires soon and can only be used once.<br/><br/><a href='{resetUrl}' style='display:inline-block;padding:10px 20px;background:#8b4513;color:#ffffff;text-decoration:none;border-radius:4px;'>Reset Password</a><br/><br/>Or copy this URL:<br/><code>{resetUrl}</code>"),
            $"Hello {displayName},\n\nUse this link to reset your Shelfwise password:\n{resetUrl}"
        );

    public static (string Subject, string HtmlBody, string TextBody) BuildEmailConfirmationLink(string displayName, string confirmationUrl) =>
        (
            "Verify your Shelfwise email address",
            BuildNoticeHtmlTemplate(
                displayName,
                "Welcome to Shelfwise",
                $"Thank you for registering. Confirm your email address by clicking below:<br/><br/><a href='{confirmationUrl}' style='display:inline-block;padding:10px 20px;background:#8b4513;color:#ffffff;text-decoration:none;border-radius:4px;'>Verify Email Address</a><br/><br/>Or copy this URL:<br/><code>{confirmationUrl}</code>"),
            $"Hello {displayName},\n\nConfirm your Shelfwise email address:\n{confirmationUrl}"
        );

    public static (string Subject, string HtmlBody, string TextBody) BuildSecurityNotification(string displayName, string subject, string message) =>
        (
            subject,
            BuildNoticeHtmlTemplate(
                displayName,
                subject,
                $"{message}<br/><br/>If you performed this action, no further steps are required. If you did not authorize this, please contact library administration immediately."),
            $"Hello {displayName},\n\n{message}"
        );

    public static string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2 || parts[0].Length <= 2) return "***@***.***";
        return $"{parts[0][0]}***{parts[0][^1]}@{parts[1]}";
    }

    public static string BuildOtpHtmlTemplate(
        string displayName,
        string heading,
        string description,
        string otpCode,
        string footerNote)
    {
        return $"""
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset="utf-8" />
                <title>{heading}</title>
            </head>
            <body style="margin:0;padding:24px;background-color:#f8f5f0;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;color:#2b2621;">
                <div style="max-width:540px;margin:0 auto;background:#ffffff;border:1px solid #e6ded3;border-radius:8px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.05);">
                    <div style="background:#3e2723;padding:20px 24px;border-bottom:3px solid #8b4513;">
                        <h1 style="margin:0;font-size:20px;font-weight:600;color:#f8f5f0;letter-spacing:0.5px;">
                            Shelfwise<span style="color:#d4a373;">.</span> Library Archive
                        </h1>
                    </div>
                    <div style="padding:28px 24px;">
                        <h2 style="margin:0 0 12px;font-size:18px;color:#3e2723;">{heading}</h2>
                        <p style="margin:0 0 16px;font-size:14px;line-height:1.6;color:#554d45;">Hello {displayName},</p>
                        <p style="margin:0 0 24px;font-size:14px;line-height:1.6;color:#554d45;">{description}</p>
                        
                        <div style="text-align:center;margin:28px 0;padding:18px;background:#fdfbf7;border:2px dashed #d4a373;border-radius:6px;">
                            <span style="font-family:'Courier New',Courier,monospace;font-size:32px;font-weight:bold;letter-spacing:8px;color:#8b4513;">
                                {otpCode}
                            </span>
                        </div>
                        
                        <p style="margin:0 0 16px;font-size:12px;line-height:1.5;color:#7d746a;">{footerNote}</p>
                        <p style="margin:0;font-size:12px;line-height:1.5;color:#7d746a;"><strong>Security Tip:</strong> Shelfwise staff will never ask you for this verification code.</p>
                    </div>
                    <div style="background:#f4efe8;padding:14px 24px;border-top:1px solid #e6ded3;font-size:11px;color:#8d8377;text-align:center;">
                        Shelfwise Digital Library System &bull; Safeguarding reading records and intellectual discovery
                    </div>
                </div>
            </body>
            </html>
            """;
    }

    private static string BuildNoticeHtmlTemplate(
        string displayName,
        string heading,
        string contentHtml)
    {
        return $"""
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset="utf-8" />
                <title>{heading}</title>
            </head>
            <body style="margin:0;padding:24px;background-color:#f8f5f0;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;color:#2b2621;">
                <div style="max-width:540px;margin:0 auto;background:#ffffff;border:1px solid #e6ded3;border-radius:8px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.05);">
                    <div style="background:#3e2723;padding:20px 24px;border-bottom:3px solid #8b4513;">
                        <h1 style="margin:0;font-size:20px;font-weight:600;color:#f8f5f0;letter-spacing:0.5px;">
                            Shelfwise<span style="color:#d4a373;">.</span> Library Archive
                        </h1>
                    </div>
                    <div style="padding:28px 24px;">
                        <h2 style="margin:0 0 12px;font-size:18px;color:#3e2723;">{heading}</h2>
                        <p style="margin:0 0 16px;font-size:14px;line-height:1.6;color:#554d45;">Hello {displayName},</p>
                        <div style="font-size:14px;line-height:1.6;color:#554d45;margin-bottom:24px;">
                            {contentHtml}
                        </div>
                    </div>
                    <div style="background:#f4efe8;padding:14px 24px;border-top:1px solid #e6ded3;font-size:11px;color:#8d8377;text-align:center;">
                        Shelfwise Digital Library System &bull; Automated Security Dispatch
                    </div>
                </div>
            </body>
            </html>
            """;
    }
}
