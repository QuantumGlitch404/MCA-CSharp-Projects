namespace LibraryManagementSystem.Models;

public enum OtpPurpose
{
    Registration = 1,
    PasswordRecovery = 2,
    TwoFactorLogin = 3,
    EmailChange = 4
}

public sealed class EmailOtpChallenge
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
    public string OtpHash { get; set; } = string.Empty;
    public string OtpSalt { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime LastSentAtUtc { get; set; } = DateTime.UtcNow;
    public int AttemptCount { get; set; }
    public int MaxAttempts { get; set; } = 5;
    public bool IsConsumed { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
    public string CorrelationToken { get; set; } = string.Empty;
    public string? TargetData { get; set; }
    public string? IpAddress { get; set; }
}
