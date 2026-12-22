using System.Security.Cryptography;
using System.Text;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services;

public sealed record OtpChallengeResult(
    bool Succeeded,
    string? ErrorMessage,
    string? CorrelationToken,
    string? PlaintextOtpForSending,
    int CooldownSecondsRemaining = 0);

public sealed record OtpVerificationResult(
    bool Succeeded,
    string? ErrorMessage,
    EmailOtpChallenge? Challenge,
    bool MaxAttemptsExceeded = false);

public interface IOtpSecurityService
{
    Task<OtpChallengeResult> CreateChallengeAsync(
        string email,
        OtpPurpose purpose,
        string? userId = null,
        string? targetData = null,
        string? ipAddress = null,
        CancellationToken cancellationToken = default);

    Task<OtpChallengeResult> ResendOtpAsync(
        string correlationToken,
        string? ipAddress = null,
        CancellationToken cancellationToken = default);

    Task<OtpVerificationResult> VerifyOtpAsync(
        string correlationToken,
        string code,
        CancellationToken cancellationToken = default);

    Task<bool> VerifyTwoFactorCodeAsync(
        string userId,
        string email,
        string code,
        CancellationToken cancellationToken = default);

    Task<EmailOtpChallenge?> GetChallengeByTokenAsync(
        string correlationToken,
        CancellationToken cancellationToken = default);
}

public sealed class OtpSecurityService(ApplicationDbContext db, ILogger<OtpSecurityService> logger) : IOtpSecurityService
{
    private static readonly TimeSpan OtpValidity = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);
    private const int MaxAttemptsPerChallenge = 5;

    public async Task<OtpChallengeResult> CreateChallengeAsync(
        string email,
        OtpPurpose purpose,
        string? userId = null,
        string? targetData = null,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        // 1. Check for existing active challenge to enforce resend cooldown
        var existingActive = await db.EmailOtpChallenges
            .Where(c => c.Email == normalizedEmail && c.Purpose == purpose && !c.IsConsumed && c.ExpiresAtUtc > DateTime.UtcNow)
            .OrderByDescending(c => c.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (existingActive is not null)
        {
            var elapsed = DateTime.UtcNow - existingActive.LastSentAtUtc;
            if (elapsed < ResendCooldown)
            {
                var remaining = (int)Math.Ceiling((ResendCooldown - elapsed).TotalSeconds);
                return new OtpChallengeResult(false, $"Please wait {remaining} seconds before requesting a new code.",
                    existingActive.CorrelationToken, null, remaining);
            }

            // Invalidate previous active challenge atomically
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE EmailOtpChallenges SET IsConsumed = 1, ConsumedAtUtc = {DateTime.UtcNow} WHERE Id = {existingActive.Id} AND IsConsumed = 0",
                cancellationToken);
        }

        // 2. Generate cryptographically secure 6-digit OTP
        var rawOtp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString("D6");
        var salt = Guid.NewGuid().ToString("N");
        var hash = ComputeHash(rawOtp, salt);
        var correlationToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");

        var challenge = new EmailOtpChallenge
        {
            UserId = userId,
            Email = normalizedEmail,
            Purpose = purpose,
            OtpHash = hash,
            OtpSalt = salt,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.Add(OtpValidity),
            LastSentAtUtc = DateTime.UtcNow,
            AttemptCount = 0,
            MaxAttempts = MaxAttemptsPerChallenge,
            IsConsumed = false,
            CorrelationToken = correlationToken,
            TargetData = targetData,
            IpAddress = ipAddress
        };

        db.EmailOtpChallenges.Add(challenge);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Issued {Purpose} OTP challenge for {EmailMasked}",
            purpose, MaskEmail(normalizedEmail));

        return new OtpChallengeResult(true, null, correlationToken, rawOtp);
    }

    public async Task<OtpChallengeResult> ResendOtpAsync(
        string correlationToken,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(correlationToken))
            return new OtpChallengeResult(false, "Invalid verification session.", null, null);

        var existing = await db.EmailOtpChallenges
            .FirstOrDefaultAsync(c => c.CorrelationToken == correlationToken, cancellationToken);

        if (existing is null)
            return new OtpChallengeResult(false, "Verification session expired or not found.", null, null);

        var elapsed = DateTime.UtcNow - existing.LastSentAtUtc;
        if (elapsed < ResendCooldown)
        {
            var remaining = (int)Math.Ceiling((ResendCooldown - elapsed).TotalSeconds);
            return new OtpChallengeResult(false, $"Please wait {remaining} seconds before requesting a new code.",
                correlationToken, null, remaining);
        }

        // Invalidate current and issue new challenge under the same correlation token
        var rawOtp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString("D6");
        var salt = Guid.NewGuid().ToString("N");
        var hash = ComputeHash(rawOtp, salt);

        existing.OtpHash = hash;
        existing.OtpSalt = salt;
        existing.ExpiresAtUtc = DateTime.UtcNow.Add(OtpValidity);
        existing.LastSentAtUtc = DateTime.UtcNow;
        existing.AttemptCount = 0; // Fresh attempts for new code
        existing.IsConsumed = false;
        existing.ConsumedAtUtc = null;
        existing.IpAddress = ipAddress ?? existing.IpAddress;

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Resent {Purpose} OTP for {EmailMasked}",
            existing.Purpose, MaskEmail(existing.Email));

        return new OtpChallengeResult(true, null, existing.CorrelationToken, rawOtp);
    }

    public async Task<OtpVerificationResult> VerifyOtpAsync(
        string correlationToken,
        string code,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(correlationToken) || string.IsNullOrWhiteSpace(code))
            return new OtpVerificationResult(false, "Please provide the complete 6-digit code.", null);

        var cleanCode = code.Trim().Replace(" ", "").Replace("-", "");
        if (cleanCode.Length != 6 || !int.TryParse(cleanCode, out _))
            return new OtpVerificationResult(false, "The code must be exactly 6 digits.", null);

        var challenge = await db.EmailOtpChallenges
            .FirstOrDefaultAsync(c => c.CorrelationToken == correlationToken, cancellationToken);

        if (challenge is null)
            return new OtpVerificationResult(false, "Verification session expired or invalid.", null);

        if (challenge.IsConsumed)
            return new OtpVerificationResult(false, "This code has already been used. Please request a new code.", challenge);

        if (DateTime.UtcNow > challenge.ExpiresAtUtc)
        {
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE EmailOtpChallenges SET IsConsumed = 1 WHERE Id = {challenge.Id}", cancellationToken);
            return new OtpVerificationResult(false, "This verification code has expired. Please request a new code.", challenge);
        }

        // Constant-time hash verification
        var candidateHash = ComputeHash(cleanCode, challenge.OtpSalt);
        var isMatch = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(candidateHash),
            Encoding.UTF8.GetBytes(challenge.OtpHash));

        if (!isMatch)
        {
            // Atomically increment attempt count and lock out if max reached
            challenge.AttemptCount++;
            var isLocked = challenge.AttemptCount >= challenge.MaxAttempts;
            await db.Database.ExecuteSqlInterpolatedAsync(
                $@"UPDATE EmailOtpChallenges 
                   SET AttemptCount = AttemptCount + 1,
                       IsConsumed = CASE WHEN AttemptCount + 1 >= MaxAttempts THEN 1 ELSE IsConsumed END
                   WHERE Id = {challenge.Id} AND IsConsumed = 0", cancellationToken);

            if (isLocked)
            {
                challenge.IsConsumed = true;
                logger.LogWarning("OTP challenge exceeded maximum attempts for {EmailMasked}", MaskEmail(challenge.Email));
                return new OtpVerificationResult(false, "Too many incorrect attempts. This code is now invalid. Please request a new code.", challenge, true);
            }

            var remaining = challenge.MaxAttempts - challenge.AttemptCount;
            return new OtpVerificationResult(false, $"Incorrect code. You have {remaining} attempt(s) remaining.", challenge);
        }

        // Successfully matched hash: ATOMIC CONDITIONAL UPDATE
        // Guarantees only one concurrent thread can consume this OTP
        var now = DateTime.UtcNow;
        var affected = await db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE EmailOtpChallenges SET IsConsumed = 1, ConsumedAtUtc = {now} WHERE Id = {challenge.Id} AND IsConsumed = 0",
            cancellationToken);

        if (affected == 0)
        {
            return new OtpVerificationResult(false, "This code has already been used.", challenge);
        }

        challenge.IsConsumed = true;
        challenge.ConsumedAtUtc = now;

        logger.LogInformation("OTP verified successfully for {EmailMasked} ({Purpose})",
            MaskEmail(challenge.Email), challenge.Purpose);

        return new OtpVerificationResult(true, null, challenge);
    }

    public async Task<bool> VerifyTwoFactorCodeAsync(
        string userId,
        string email,
        string code,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(email))
            return false;

        var cleanCode = code.Trim().Replace(" ", "").Replace("-", "");
        if (cleanCode.Length != 6 || !int.TryParse(cleanCode, out _))
            return false;

        var normalizedEmail = email.Trim().ToLowerInvariant();
        var challenge = await db.EmailOtpChallenges
            .Where(c => c.Email == normalizedEmail && c.Purpose == OtpPurpose.TwoFactorLogin && !c.IsConsumed && c.ExpiresAtUtc > DateTime.UtcNow)
            .OrderByDescending(c => c.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (challenge is null)
            return false;

        var candidateHash = ComputeHash(cleanCode, challenge.OtpSalt);
        var isMatch = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(candidateHash),
            Encoding.UTF8.GetBytes(challenge.OtpHash));

        if (!isMatch)
        {
            await db.Database.ExecuteSqlInterpolatedAsync(
                $@"UPDATE EmailOtpChallenges 
                   SET AttemptCount = AttemptCount + 1,
                       IsConsumed = CASE WHEN AttemptCount + 1 >= MaxAttempts THEN 1 ELSE IsConsumed END
                   WHERE Id = {challenge.Id} AND IsConsumed = 0", cancellationToken);
            return false;
        }

        // Atomic consumption
        var now = DateTime.UtcNow;
        var affected = await db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE EmailOtpChallenges SET IsConsumed = 1, ConsumedAtUtc = {now} WHERE Id = {challenge.Id} AND IsConsumed = 0",
            cancellationToken);

        return affected > 0;
    }

    public async Task<EmailOtpChallenge?> GetChallengeByTokenAsync(
        string correlationToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(correlationToken)) return null;
        return await db.EmailOtpChallenges.AsNoTracking()
            .FirstOrDefaultAsync(c => c.CorrelationToken == correlationToken, cancellationToken);
    }

    private static string ComputeHash(string otp, string salt)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes($"{salt}:{otp}:{salt}");
        var hashBytes = sha.ComputeHash(bytes);
        return Convert.ToHexString(hashBytes);
    }

    private static string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2 || parts[0].Length <= 2) return "***@***.***";
        return $"{parts[0][0]}***{parts[0][^1]}@{parts[1]}";
    }
}
