using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.Services;

public sealed class EmailOtpTwoFactorTokenProvider(
    IOtpSecurityService otpService,
    IShelfwiseEmailSender emailSender,
    ILogger<EmailOtpTwoFactorTokenProvider> logger)
    : IUserTwoFactorTokenProvider<ApplicationUser>
{
    public const string ProviderName = "EmailOtp";

    public Task<bool> CanGenerateTwoFactorTokenAsync(UserManager<ApplicationUser> manager, ApplicationUser user)
    {
        return Task.FromResult(user.EmailConfirmed && !string.IsNullOrWhiteSpace(user.Email));
    }

    public async Task<string> GenerateAsync(string purpose, UserManager<ApplicationUser> manager, ApplicationUser user)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            return string.Empty;

        var result = await otpService.CreateChallengeAsync(
            email: user.Email,
            purpose: OtpPurpose.TwoFactorLogin,
            userId: user.Id);

        if (!result.Succeeded || string.IsNullOrWhiteSpace(result.PlaintextOtpForSending))
        {
            logger.LogError("Failed to create two-factor OTP challenge for user {UserId}", user.Id);
            return string.Empty;
        }

        // Send OTP email
        var emailResult = await emailSender.SendTwoFactorOtpAsync(
            recipient: user.Email,
            displayName: user.UserName ?? "Reader",
            otpCode: result.PlaintextOtpForSending);

        if (!emailResult.AcceptedByProvider && emailSender.IsConfigured)
        {
            logger.LogWarning("Two-factor OTP email delivery failed for user {UserId}: {Reason}",
                user.Id, emailResult.FailureReason);
        }

        // Return correlation token as the provider reference token
        return result.CorrelationToken ?? string.Empty;
    }

    public async Task<bool> ValidateAsync(string purpose, string token, UserManager<ApplicationUser> manager, ApplicationUser user)
    {
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(user.Email))
            return false;

        return await otpService.VerifyTwoFactorCodeAsync(user.Id, user.Email, token);
    }
}
