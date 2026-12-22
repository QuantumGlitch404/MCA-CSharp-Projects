using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace LibraryManagementSystem.Services;

/// <summary>
/// Sends transactional emails over HTTPS using Brevo's v3 transactional email API.
/// </summary>
public sealed class BrevoApiEmailSender(
    IHttpClientFactory httpClientFactory,
    IOptions<EmailSettings> options,
    ILogger<BrevoApiEmailSender> logger) : IShelfwiseEmailSender
{
    public const string HttpClientName = "BrevoEmailApi";
    public const string EndpointUrl = "https://api.brevo.com/v3/smtp/email";

    private readonly EmailSettings settings = options.Value;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(settings.BrevoApiKey) &&
        !string.IsNullOrWhiteSpace(settings.FromAddress);

    public Task<EmailSendResult> SendRegistrationOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default) =>
        SendRegistrationOtpAsync(recipient, displayName, otpCode, null, cancellationToken);

    public Task<EmailSendResult> SendRegistrationOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, text) = ShelfwiseEmailTemplates.BuildRegistrationOtp(displayName, otpCode);
        return SendEmailAsync(recipient, subject, html, text, "RegistrationOtp", correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendPasswordResetOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default) =>
        SendPasswordResetOtpAsync(recipient, displayName, otpCode, null, cancellationToken);

    public Task<EmailSendResult> SendPasswordResetOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, text) = ShelfwiseEmailTemplates.BuildPasswordResetOtp(displayName, otpCode);
        return SendEmailAsync(recipient, subject, html, text, "PasswordResetOtp", correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendTwoFactorOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default) =>
        SendTwoFactorOtpAsync(recipient, displayName, otpCode, null, cancellationToken);

    public Task<EmailSendResult> SendTwoFactorOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, text) = ShelfwiseEmailTemplates.BuildTwoFactorOtp(displayName, otpCode);
        return SendEmailAsync(recipient, subject, html, text, "TwoFactorOtp", correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendEmailChangeOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        CancellationToken cancellationToken = default) =>
        SendEmailChangeOtpAsync(recipient, displayName, otpCode, null, cancellationToken);

    public Task<EmailSendResult> SendEmailChangeOtpAsync(
        string recipient,
        string displayName,
        string otpCode,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, text) = ShelfwiseEmailTemplates.BuildEmailChangeOtp(displayName, otpCode);
        return SendEmailAsync(recipient, subject, html, text, "EmailChangeOtp", correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendPasswordResetLinkAsync(
        string recipient,
        string displayName,
        string resetUrl,
        CancellationToken cancellationToken = default) =>
        SendPasswordResetLinkAsync(recipient, displayName, resetUrl, null, cancellationToken);

    public Task<EmailSendResult> SendPasswordResetLinkAsync(
        string recipient,
        string displayName,
        string resetUrl,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, text) = ShelfwiseEmailTemplates.BuildPasswordResetLink(displayName, resetUrl);
        return SendEmailAsync(recipient, subject, html, text, "PasswordResetLink", correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendEmailConfirmationLinkAsync(
        string recipient,
        string displayName,
        string confirmationUrl,
        CancellationToken cancellationToken = default) =>
        SendEmailConfirmationLinkAsync(recipient, displayName, confirmationUrl, null, cancellationToken);

    public Task<EmailSendResult> SendEmailConfirmationLinkAsync(
        string recipient,
        string displayName,
        string confirmationUrl,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (subject, html, text) = ShelfwiseEmailTemplates.BuildEmailConfirmationLink(displayName, confirmationUrl);
        return SendEmailAsync(recipient, subject, html, text, "EmailConfirmationLink", correlationId, cancellationToken);
    }

    public Task<EmailSendResult> SendSecurityNotificationAsync(
        string recipient,
        string displayName,
        string subject,
        string message,
        CancellationToken cancellationToken = default) =>
        SendSecurityNotificationAsync(recipient, displayName, subject, message, null, cancellationToken);

    public Task<EmailSendResult> SendSecurityNotificationAsync(
        string recipient,
        string displayName,
        string subject,
        string message,
        string? correlationId,
        CancellationToken cancellationToken = default)
    {
        var (_, html, text) = ShelfwiseEmailTemplates.BuildSecurityNotification(displayName, subject, message);
        return SendEmailAsync(recipient, subject, html, text, "SecurityNotification", correlationId, cancellationToken);
    }

    private async Task<EmailSendResult> SendEmailAsync(
        string recipient,
        string subject,
        string htmlBody,
        string textBody,
        string emailType,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        var maskedRecipient = ShelfwiseEmailTemplates.MaskEmail(recipient);
        var timestamp = DateTime.UtcNow;

        logger.LogInformation(
            "[EmailDispatch] Started: Provider=BrevoApi, EmailType={EmailType}, Recipient={RecipientMasked}, CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
            emailType, maskedRecipient, correlationId ?? "none", timestamp);

        if (!IsConfigured)
        {
            logger.LogWarning(
                "[EmailDispatch] Rejected: Brevo API is not configured. Missing BrevoApiKey or FromAddress. CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
                correlationId ?? "none", timestamp);

            return new EmailSendResult(false, "Email API delivery is not configured on this server.", correlationId, timestamp, "Missing BrevoApiKey or FromAddress");
        }

        try
        {
            var payload = new BrevoSendEmailRequest(
                new BrevoContact(settings.FromName, settings.FromAddress!),
                new[] { new BrevoContact(null, recipient) },
                subject,
                htmlBody,
                textBody);

            using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl);
            request.Headers.TryAddWithoutValidation("api-key", settings.BrevoApiKey);
            request.Content = JsonContent.Create(payload);

            var client = httpClientFactory.CreateClient(HttpClientName);
            using var response = await client.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                logger.LogInformation(
                    "[EmailDispatch] Accepted: Delivery accepted by BrevoApi. EmailType={EmailType}, StatusCode={StatusCode}, Recipient={RecipientMasked}, CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
                    emailType, (int)response.StatusCode, maskedRecipient, correlationId ?? "none", DateTime.UtcNow);

                return new EmailSendResult(true, null, correlationId, DateTime.UtcNow, $"Accepted by BrevoApi ({(int)response.StatusCode})");
            }

            logger.LogError(
                "[EmailDispatch] Rejected: Brevo API returned non-success status. EmailType={EmailType}, StatusCode={StatusCode}, Recipient={RecipientMasked}, CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
                emailType, (int)response.StatusCode, maskedRecipient, correlationId ?? "none", DateTime.UtcNow);

            return new EmailSendResult(false, "The email provider rejected delivery.", correlationId, DateTime.UtcNow, $"BrevoApi HTTP {(int)response.StatusCode}");
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(
                "[EmailDispatch] Rejected: Brevo API request timed out. EmailType={EmailType}, ExceptionType={ExceptionType}, Recipient={RecipientMasked}, CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
                emailType, ex.GetType().Name, maskedRecipient, correlationId ?? "none", DateTime.UtcNow);

            return new EmailSendResult(false, "The email service timed out while sending.", correlationId, DateTime.UtcNow, $"{ex.GetType().Name}: Request timeout");
        }
        catch (Exception ex)
        {
            logger.LogError(
                "[EmailDispatch] Rejected: Brevo API transport failure. EmailType={EmailType}, ExceptionType={ExceptionType}, Recipient={RecipientMasked}, CorrelationId={CorrelationId}, Timestamp={Timestamp:O}",
                emailType, ex.GetType().Name, maskedRecipient, correlationId ?? "none", DateTime.UtcNow);

            return new EmailSendResult(false, "An error occurred while connecting to the email service.", correlationId, DateTime.UtcNow, ex.GetType().Name);
        }
    }

    private sealed record BrevoContact(
        [property: JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Name,
        [property: JsonPropertyName("email")] string Email);

    private sealed record BrevoSendEmailRequest(
        [property: JsonPropertyName("sender")] BrevoContact Sender,
        [property: JsonPropertyName("to")] BrevoContact[] To,
        [property: JsonPropertyName("subject")] string Subject,
        [property: JsonPropertyName("htmlContent")] string HtmlContent,
        [property: JsonPropertyName("textContent")] string TextContent);
}
