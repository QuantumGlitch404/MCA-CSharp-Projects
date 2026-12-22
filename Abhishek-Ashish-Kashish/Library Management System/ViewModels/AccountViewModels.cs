using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.ViewModels;

public sealed class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
    public bool IsGoogleConfigured { get; set; }
}

public sealed class ForgotPasswordViewModel
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;
}

public sealed class ResetPasswordViewModel
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Token { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), MinLength(10), StringLength(100)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
    [Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class RegisterViewModel
{
    [Required, StringLength(120)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;
    [Phone, StringLength(30)]
    public string? PhoneNumber { get; set; }
    [StringLength(300)]
    public string? Address { get; set; }
    [Required, DataType(DataType.Password), MinLength(10)]
    public string Password { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Compare(nameof(Password))]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the library terms and reader code of conduct.")]
    [Display(Name = "I agree to the Library Terms of Service and Privacy Policy")]
    public bool TermsAccepted { get; set; } = true;
    public bool IsGoogleConfigured { get; set; }
}

public sealed class ConfirmEmailViewModel
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }
    public string? Email { get; set; }
}

public sealed class VerifyEmailOtpViewModel
{
    [Required]
    public string CorrelationToken { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the 6-digit verification code.")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "Verification code must be 6 digits.")]
    [RegularExpression("^[0-9]{6}$", ErrorMessage = "Enter digits only.")]
    [Display(Name = "Verification Code")]
    public string OtpCode { get; set; } = string.Empty;

    public int CooldownSeconds { get; set; }
}

public sealed class VerifyRecoveryOtpViewModel
{
    [Required]
    public string CorrelationToken { get; set; } = string.Empty;

    public string MaskedEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the 6-digit recovery code.")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "Recovery code must be 6 digits.")]
    [RegularExpression("^[0-9]{6}$", ErrorMessage = "Enter digits only.")]
    [Display(Name = "Recovery Code")]
    public string OtpCode { get; set; } = string.Empty;

    public int CooldownSeconds { get; set; }
}

public sealed class SetNewPasswordViewModel
{
    [Required]
    public string AuthToken { get; set; } = string.Empty;

    public string? CorrelationToken { get; set; }
    public string? ResetToken { get; set; }
    public string? Email { get; set; }

    [Required, DataType(DataType.Password), MinLength(10)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
    [Display(Name = "Confirm New Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class TwoFactorLoginViewModel
{
    [Required]
    public string CorrelationToken { get; set; } = string.Empty;

    public string MaskedEmail { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }

    [Display(Name = "Two-Factor Code")]
    public string? OtpCode { get; set; }

    [Display(Name = "Backup Recovery Code")]
    public string? RecoveryCode { get; set; }

    public bool UseRecoveryCode { get; set; }
    public int CooldownSeconds { get; set; }
}

public sealed class EnableTwoFactorViewModel
{
    [Required, DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string CurrentPassword { get; set; } = string.Empty;

    public List<string>? GeneratedRecoveryCodes { get; set; }
}

public sealed class ActiveSessionsViewModel
{
    public List<Services.ActiveSessionDto> Sessions { get; set; } = new();
    public string? CurrentSessionId { get; set; }
}

public sealed class ChangeEmailViewModel
{
    public string CurrentEmail { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    [Display(Name = "New Email Address")]
    public string NewEmail { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string Password { get; set; } = string.Empty;
}

public sealed class ResendEmailConfirmationViewModel
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;
}

public sealed class ExternalLoginConfirmationViewModel
{
    [Required, StringLength(120)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    public string? PhoneNumber { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the library terms and reader code of conduct.")]
    [Display(Name = "I agree to the Library Terms of Service and Privacy Policy")]
    public bool TermsAccepted { get; set; } = true;

    public string? ReturnUrl { get; set; }
    public string LoginProvider { get; set; } = "Google";
}

public sealed class AccountSecurityViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool HasPassword { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public int ActiveSessionsCount { get; set; }
    public int UnusedRecoveryCodesCount { get; set; }
    public bool IsGoogleLinked { get; set; }
    public string? GoogleEmail { get; set; }
    public bool IsGoogleConfigured { get; set; }
    public bool IsSmtpConfigured { get; set; }
    public IList<UserLoginInfo> CurrentLogins { get; set; } = new List<UserLoginInfo>();
    public string? StatusMessage { get; set; }
    public string? ErrorMessage { get; set; }
}

public sealed class SetPasswordViewModel
{
    [Required, DataType(DataType.Password), MinLength(10)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class BookFormViewModel
{
    public int Id { get; set; }
    public string? RowVersion { get; set; }
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;
    [Required, StringLength(160)]
    public string Author { get; set; } = string.Empty;
    [StringLength(32), ValidIsbn]
    public string? Isbn { get; set; }
    [Required, StringLength(80)]
    public string Category { get; set; } = string.Empty;
    [StringLength(160)]
    public string? Publisher { get; set; }
    [Range(1450, 2100)]
    public int? PublicationYear { get; set; }
    [StringLength(2000)]
    public string? Description { get; set; }
    [Range(0, 100000)]
    public int TotalQuantity { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class ValidIsbnAttribute : ValidationAttribute
{
    public ValidIsbnAttribute() : base("Enter a valid ISBN-10 or ISBN-13.")
    {
    }

    public override bool IsValid(object? value) =>
        value is null || value is string text && IsbnRules.IsValid(text);
}

public sealed class IssueBookViewModel
{
    [Range(1, int.MaxValue)]
    public int MemberId { get; set; }
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }
}

public sealed class FinePaymentViewModel
{
    [Range(0.01, 1000000)]
    public decimal Amount { get; set; }

    [EnumDataType(typeof(FinePaymentMethod))]
    public FinePaymentMethod PaymentMethod { get; set; }

    [StringLength(120)]
    public string? ReferenceNumber { get; set; }
}

public sealed class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }
}

public sealed class ReturnBookViewModel
{
    [Required]
    public int IssueId { get; set; }

    [StringLength(300)]
    public string? Remarks { get; set; }
}

public sealed class MarkLostViewModel
{
    [Required]
    public int IssueId { get; set; }

    [StringLength(300)]
    public string? Remarks { get; set; }
}

public sealed class LibrarySettingsViewModel
{
    [Range(1, 365)]
    [Display(Name = "Standard Loan Duration (Days)")]
    public int LoanPeriodDays { get; set; } = 14;

    [Range(0, 10000)]
    [Display(Name = "Daily Overdue Fine Rate (₹)")]
    public decimal FineRatePerDay { get; set; } = 5.00m;

    [Range(1, 50)]
    [Display(Name = "Maximum Active Loans Per Member")]
    public int MaxBooksPerMember { get; set; } = 5;

    [Range(0, 50000)]
    [Display(Name = "Lost Book Standard Penalty Fee (₹)")]
    public decimal LostBookPenaltyFee { get; set; } = 250.00m;

    [Range(0, 30)]
    [Display(Name = "Overdue Grace Period (Days)")]
    public int GracePeriodDays { get; set; } = 0;

    [Required, StringLength(80)]
    [Display(Name = "Library Timezone Identifier")]
    public string TimeZoneId { get; set; } = "Asia/Kolkata";
}

public sealed class ChangePasswordViewModel
{
    [Required, DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), MinLength(10)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
    [Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class AdminProfileViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string DisplayName { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    public string? PhoneNumber { get; set; }
}
