using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;

namespace LibraryManagementSystem.Controllers;

public sealed class AccountController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IShelfwiseEmailSender emailSender,
    ActivityLogService activityLogs,
    IOtpSecurityService otpService,
    ISessionTrackingService sessionTracking,
    IWebHostEnvironment environment,
    IConfiguration configuration,
    IDataProtectionProvider dataProtectionProvider) : Controller
{
    private readonly IDataProtector _recoveryProtector = dataProtectionProvider.CreateProtector("Shelfwise.PasswordRecovery.v1");

    private bool IsGoogleConfigured =>
        !string.IsNullOrWhiteSpace(configuration["Authentication:Google:ClientId"]) &&
        !string.IsNullOrWhiteSpace(configuration["Authentication:Google:ClientSecret"]);

    #region Sign In & Sign Out

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null, string? reason = null, string? remoteError = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
        if (reason == "inactive") ModelState.AddModelError(string.Empty, "This member account is inactive.");
        if (reason == "session_revoked") ModelState.AddModelError(string.Empty, "Your session has ended or was revoked. Please sign in again.");
        if (!string.IsNullOrWhiteSpace(remoteError)) ModelState.AddModelError(string.Empty, remoteError);
        return View(new LoginViewModel
        {
            ReturnUrl = returnUrl,
            IsGoogleConfigured = IsGoogleConfigured
        });
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        model.IsGoogleConfigured = IsGoogleConfigured;
        if (!ModelState.IsValid) return View(model);

        var user = await userManager.FindByEmailAsync(model.Email.Trim());
        if (user is null || string.IsNullOrWhiteSpace(user.UserName))
        {
            await activityLogs.RecordSecurityAsync(null, "LoginFailed", "Authentication",
                "A sign-in attempt did not match an account.", "Failure", "Warning", cancellationToken: cancellationToken);
            ModelState.AddModelError(string.Empty, "Email or password is incorrect.");
            return View(model);
        }

        // Check account active status before checking credentials
        if (!user.IsActive)
        {
            await activityLogs.RecordSecurityAsync(user.Id, "LoginBlockedInactive", "Authentication",
                "Sign-in blocked for deactivated user.", "Failure", "Warning", "User", user.Id, cancellationToken);
            ModelState.AddModelError(string.Empty, "This account has been deactivated. Please contact the administrator.");
            return View(model);
        }

        var member = await db.Members.AsNoTracking().FirstOrDefaultAsync(item => item.UserId == user.Id, cancellationToken);
        if (member is { IsActive: false })
        {
            await activityLogs.RecordSecurityAsync(user.Id, "LoginBlockedInactive", "Authentication",
                "Sign-in blocked for inactive cardholder.", "Failure", "Warning", "User", user.Id, cancellationToken);
            ModelState.AddModelError(string.Empty, "This member account has been deactivated. Please contact the administrator.");
            return View(model);
        }

        // Check password
        var checkPasswordResult = await signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);
        if (checkPasswordResult.IsLockedOut)
        {
            await activityLogs.RecordSecurityAsync(user.Id, "LoginLocked", "Authentication",
                "Sign-in blocked because the account is locked.", "Failure", "Warning", "User", user.Id, cancellationToken);
            ModelState.AddModelError(string.Empty, "This account is locked due to multiple failed login attempts. Please wait 15 minutes before retrying.");
            return View(model);
        }

        if (!checkPasswordResult.Succeeded)
        {
            await activityLogs.RecordSecurityAsync(user.Id, "LoginFailed", "Authentication",
                "A sign-in attempt failed with incorrect password.", "Failure", "Warning", "User", user.Id, cancellationToken);
            ModelState.AddModelError(string.Empty, "Email or password is incorrect.");
            return View(model);
        }

        // Check email confirmation policy
        if (!user.EmailConfirmed && !await userManager.IsInRoleAsync(user, "Admin") && !await userManager.IsInRoleAsync(user, "Staff"))
        {
            await activityLogs.RecordSecurityAsync(user.Id, "LoginBlockedUnverified", "Authentication",
                "Sign-in blocked because email is not yet confirmed.", "Failure", "Information", "User", user.Id, cancellationToken);
            
            // Generate verification challenge and redirect to OTP screen
            var regChallenge = await otpService.CreateChallengeAsync(user.Email!, OtpPurpose.Registration, user.Id,
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(), cancellationToken: cancellationToken);
            if (regChallenge.Succeeded && regChallenge.PlaintextOtpForSending is not null)
            {
                await emailSender.SendRegistrationOtpAsync(user.Email!, member?.FullName ?? user.UserName ?? "Reader",
                    regChallenge.PlaintextOtpForSending, cancellationToken);
                TempData["Info"] = "Please enter the verification code sent to your email to activate your account.";
                return RedirectToAction(nameof(VerifyEmailOtp), new { token = regChallenge.CorrelationToken });
            }

            ModelState.AddModelError(string.Empty, "You must verify your email address before signing in. Check your inbox.");
            return View(model);
        }

        // Check Optional Two-Factor Authentication (2FA)
        if (user.TwoFactorEnabled)
        {
            var pwdSignInResult = await signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (pwdSignInResult.RequiresTwoFactor)
            {
                // Generate 2FA token via Identity's provider which dispatches the branded OTP email
                await userManager.GenerateTwoFactorTokenAsync(user, EmailOtpTwoFactorTokenProvider.ProviderName);

                await activityLogs.RecordSecurityAsync(user.Id, "TwoFactorChallengeIssued", "Authentication",
                    "2FA challenge issued for sign-in.", "Pending", "Information", "User", user.Id, cancellationToken);

                return RedirectToAction(nameof(VerifyTwoFactor), new
                {
                    returnUrl = model.ReturnUrl,
                    rememberMe = model.RememberMe
                });
            }

            if (pwdSignInResult.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "This account is locked due to multiple failed login attempts.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Email or password is incorrect.");
            return View(model);
        }

        // Complete standard sign-in with server-side session tracking
        var session = await sessionTracking.CreateSessionAsync(user.Id, HttpContext, cancellationToken);
        await signInManager.SignInWithClaimsAsync(user, model.RememberMe, new[]
        {
            new Claim(SessionTrackingService.SessionClaimType, session.Id)
        });

        await activityLogs.RecordAsync(user.Id, "LoginSucceeded", "Authentication", "You logged in.",
            entityType: "User", entityReference: user.Id, securityEvent: true, cancellationToken: cancellationToken);

        if (Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl!);
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        var userId = userManager.GetUserId(User);
        var sessionId = User.FindFirstValue(SessionTrackingService.SessionClaimType);
        if (sessionId is not null && userId is not null)
        {
            await sessionTracking.RevokeSessionAsync(sessionId, userId);
        }

        if (userId is not null)
        {
            await activityLogs.RecordAsync(userId, "Logout", "Authentication", "You logged out.",
                entityType: "User", entityReference: userId, securityEvent: true);
        }

        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    #endregion

    #region Two-Factor Verification (2FA)

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> VerifyTwoFactor(string? returnUrl = null, bool rememberMe = false)
    {
        var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
        if (user is null)
        {
            TempData["Error"] = "Two-factor verification session expired or invalid. Please sign in again.";
            return RedirectToAction(nameof(Login));
        }

        return View(new TwoFactorLoginViewModel
        {
            CorrelationToken = user.Id,
            MaskedEmail = MaskEmail(user.Email ?? string.Empty),
            ReturnUrl = returnUrl,
            RememberMe = rememberMe,
            CooldownSeconds = 0
        });
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyTwoFactor(TwoFactorLoginViewModel model, CancellationToken cancellationToken)
    {
        var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Two-factor verification session expired. Please sign in again.");
            return View(model);
        }

        // Handle Backup Recovery Code via native Identity APIs
        if (model.UseRecoveryCode)
        {
            if (string.IsNullOrWhiteSpace(model.RecoveryCode))
            {
                ModelState.AddModelError(nameof(model.RecoveryCode), "Enter your recovery code.");
                return View(model);
            }

            var cleanCode = model.RecoveryCode.Trim().Replace("-", "").Replace(" ", "");
            var recoveryResult = await signInManager.TwoFactorRecoveryCodeSignInAsync(cleanCode);
            if (!recoveryResult.Succeeded)
            {
                await activityLogs.RecordSecurityAsync(user.Id, "RecoveryCodeFailed", "TwoFactor",
                    "Invalid recovery code entered.", "Failure", "Warning", "User", user.Id, cancellationToken);
                ModelState.AddModelError(nameof(model.RecoveryCode), "Invalid recovery code.");
                return View(model);
            }

            // Establish session and attach session claim
            var recoverySession = await sessionTracking.CreateSessionAsync(user.Id, HttpContext, cancellationToken);
            await signInManager.SignInWithClaimsAsync(user, model.RememberMe, new[]
            {
                new Claim(SessionTrackingService.SessionClaimType, recoverySession.Id)
            });

            await activityLogs.RecordSecurityAsync(user.Id, "RecoveryCodeConsumed", "TwoFactor",
                "User signed in using a backup recovery code.", "Success", "Warning", "User", user.Id, cancellationToken);

            TempData["Warning"] = "You used a backup recovery code to sign in. Check your remaining recovery codes in Account Security.";
            if (Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl!);
            return RedirectToAction("Index", "Dashboard");
        }

        // Handle 6-Digit Email OTP via native TwoFactorSignInAsync
        if (string.IsNullOrWhiteSpace(model.OtpCode))
        {
            ModelState.AddModelError(nameof(model.OtpCode), "Enter the 6-digit code.");
            return View(model);
        }

        var cleanOtp = model.OtpCode.Trim().Replace(" ", "").Replace("-", "");
        var signInResult = await signInManager.TwoFactorSignInAsync(
            EmailOtpTwoFactorTokenProvider.ProviderName,
            cleanOtp,
            model.RememberMe,
            rememberClient: false);

        if (!signInResult.Succeeded)
        {
            await activityLogs.RecordSecurityAsync(user.Id, "TwoFactorFailed", "TwoFactor",
                "2FA OTP verification failed.", "Failure", "Warning", "User", user.Id, cancellationToken);
            ModelState.AddModelError(nameof(model.OtpCode), "Invalid or expired verification code.");
            model.MaskedEmail = MaskEmail(user.Email ?? string.Empty);
            return View(model);
        }

        // Establish session and attach session claim
        var session = await sessionTracking.CreateSessionAsync(user.Id, HttpContext, cancellationToken);
        await signInManager.SignInWithClaimsAsync(user, model.RememberMe, new[]
        {
            new Claim(SessionTrackingService.SessionClaimType, session.Id)
        });

        await activityLogs.RecordAsync(user.Id, "TwoFactorLoginSucceeded", "Authentication",
            "Signed in with two-factor authentication.", entityType: "User", entityReference: user.Id, securityEvent: true, cancellationToken: cancellationToken);

        if (Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl!);
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendTwoFactorOtp(CancellationToken cancellationToken)
    {
        var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
        if (user is null)
        {
            TempData["Error"] = "Session expired.";
            return RedirectToAction(nameof(Login));
        }

        await userManager.GenerateTwoFactorTokenAsync(user, EmailOtpTwoFactorTokenProvider.ProviderName);
        TempData["Success"] = "A new two-factor code has been dispatched to your email.";
        return RedirectToAction(nameof(VerifyTwoFactor));
    }

    #endregion

    #region Phase 1: Registration with Email OTP

    [AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel
    {
        IsGoogleConfigured = IsGoogleConfigured
    });

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        model.IsGoogleConfigured = IsGoogleConfigured;
        if (!ModelState.IsValid) return View(model);

        var existingUser = await userManager.FindByEmailAsync(model.Email.Trim());
        if (existingUser is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email address already exists. Please sign in or use password recovery.");
            return View(model);
        }

        // Store registration details in target data
        var targetPayload = JsonSerializer.Serialize(new
        {
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim(),
            PhoneNumber = model.PhoneNumber?.Trim(),
            Address = model.Address?.Trim(),
            Password = model.Password
        });

        if (!emailSender.IsConfigured)
        {
            ModelState.AddModelError(string.Empty, "Email delivery is currently unavailable. Please contact the library administrator to complete registration.");
            return View(model);
        }

        var challengeResult = await otpService.CreateChallengeAsync(
            model.Email.Trim(),
            OtpPurpose.Registration,
            targetData: targetPayload,
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            cancellationToken: cancellationToken);

        if (!challengeResult.Succeeded)
        {
            ModelState.AddModelError(string.Empty, challengeResult.ErrorMessage ?? "Could not initiate registration.");
            return View(model);
        }

        // Send OTP email
        if (challengeResult.PlaintextOtpForSending is not null)
        {
            var emailResult = await emailSender.SendRegistrationOtpAsync(
                model.Email.Trim(),
                model.FullName.Trim(),
                challengeResult.PlaintextOtpForSending,
                challengeResult.CorrelationToken,
                cancellationToken);

            if (!emailResult.AcceptedByProvider)
            {
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE EmailOtpChallenges SET IsConsumed = 1 WHERE CorrelationToken = {challengeResult.CorrelationToken}", cancellationToken);

                ModelState.AddModelError(string.Empty, "We were unable to dispatch a verification email at this time. Please try again shortly.");
                return View(model);
            }
        }

        await activityLogs.RecordSecurityAsync(null, "RegistrationInitiated", "AccountRegistration",
            "New registration challenge created awaiting email OTP verification.", "Pending", "Information", cancellationToken: cancellationToken);

        return RedirectToAction(nameof(VerifyEmailOtp), new { token = challengeResult.CorrelationToken });
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> VerifyEmailOtp(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return RedirectToAction(nameof(Register));

        var challenge = await otpService.GetChallengeByTokenAsync(token);
        if (challenge is null || challenge.IsConsumed || challenge.Purpose != OtpPurpose.Registration)
        {
            TempData["Error"] = "Verification session expired or invalid. Please register again.";
            return RedirectToAction(nameof(Register));
        }

        return View(new VerifyEmailOtpViewModel
        {
            CorrelationToken = token,
            Email = challenge.Email,
            CooldownSeconds = Math.Max(0, (int)Math.Ceiling((challenge.LastSentAtUtc.AddSeconds(60) - DateTime.UtcNow).TotalSeconds))
        });
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyEmailOtp(VerifyEmailOtpViewModel model, CancellationToken cancellationToken)
    {
        var challenge = await otpService.GetChallengeByTokenAsync(model.CorrelationToken, cancellationToken);
        if (challenge is null || challenge.IsConsumed || challenge.Purpose != OtpPurpose.Registration)
        {
            ModelState.AddModelError(string.Empty, "Verification session expired. Please start registration again.");
            return View(model);
        }

        var result = await otpService.VerifyOtpAsync(model.CorrelationToken, model.OtpCode, cancellationToken);
        if (!result.Succeeded)
        {
            await activityLogs.RecordSecurityAsync(null, "EmailOtpFailed", "AccountRegistration",
                result.ErrorMessage ?? "Invalid registration OTP.", "Failure", "Warning", cancellationToken: cancellationToken);
            ModelState.AddModelError(nameof(model.OtpCode), result.ErrorMessage ?? "Invalid verification code.");
            model.Email = challenge.Email;
            return View(model);
        }

        // Handle existing unconfirmed account verification (e.g., from Login or ResendEmailConfirmation)
        if (!string.IsNullOrEmpty(challenge.UserId))
        {
            var existingUser = await userManager.FindByIdAsync(challenge.UserId);
            if (existingUser is null)
            {
                ModelState.AddModelError(nameof(model.OtpCode), "Verification session expired. Please request a new verification code.");
                model.Email = challenge.Email;
                return View(model);
            }

            if (!existingUser.EmailConfirmed)
            {
                existingUser.EmailConfirmed = true;
                var updateResult = await userManager.UpdateAsync(existingUser);
                if (!updateResult.Succeeded)
                {
                    foreach (var err in updateResult.Errors) ModelState.AddModelError(string.Empty, err.Description);
                    model.Email = challenge.Email;
                    return View(model);
                }
            }

            await activityLogs.RecordAsync(existingUser.Id, "EmailVerified", "AccountRegistration",
                "Account email confirmed via OTP.", entityType: "User", entityReference: existingUser.Id,
                securityEvent: true, cancellationToken: cancellationToken);

            TempData["Success"] = "Your email address has been verified. Please sign in to continue.";
            return RedirectToAction(nameof(Login));
        }

        if (string.IsNullOrWhiteSpace(challenge.TargetData))
        {
            ModelState.AddModelError(nameof(model.OtpCode), "Invalid verification code.");
            model.Email = challenge.Email;
            return View(model);
        }

        // Deserialize registration data
        using var doc = JsonDocument.Parse(challenge.TargetData);
        var root = doc.RootElement;
        var fullName = root.GetProperty("FullName").GetString()!;
        var email = root.GetProperty("Email").GetString()!;
        var phoneNumber = root.TryGetProperty("PhoneNumber", out var p) ? p.GetString() : null;
        var address = root.TryGetProperty("Address", out var a) ? a.GetString() : null;
        var password = root.GetProperty("Password").GetString()!;

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            PhoneNumber = phoneNumber,
            EmailConfirmed = true,
            IsActive = true
        };

        var created = await userManager.CreateAsync(user, password);
        if (!created.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            foreach (var err in created.Errors) ModelState.AddModelError(string.Empty, err.Description);
            model.Email = challenge.Email;
            return View(model);
        }

        // Strict role security: Member role ONLY
        var roleResult = await userManager.AddToRoleAsync(user, "Member");
        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            foreach (var err in roleResult.Errors) ModelState.AddModelError(string.Empty, err.Description);
            model.Email = challenge.Email;
            return View(model);
        }

        db.Members.Add(new Member
        {
            UserId = user.Id,
            FullName = fullName,
            PhoneNumber = phoneNumber,
            Address = address,
            RegisteredAtUtc = DateTime.UtcNow,
            IsActive = true
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        // Create initial session and sign in
        var session = await sessionTracking.CreateSessionAsync(user.Id, HttpContext, cancellationToken);
        await signInManager.SignInWithClaimsAsync(user, isPersistent: false, new[]
        {
            new Claim(SessionTrackingService.SessionClaimType, session.Id)
        });

        await activityLogs.RecordAsync(user.Id, "AccountRegisteredAndVerified", "AccountRegistration",
            "Account registered and email confirmed via OTP.", entityType: "User", entityReference: user.Id,
            securityEvent: true, cancellationToken: cancellationToken);

        return RedirectToAction(nameof(EmailVerificationSuccess));
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendRegistrationOtp(string token, CancellationToken cancellationToken)
    {
        var challenge = await otpService.GetChallengeByTokenAsync(token, cancellationToken);
        if (challenge is null || challenge.Purpose != OtpPurpose.Registration)
        {
            TempData["Error"] = "Session expired.";
            return RedirectToAction(nameof(Register));
        }

        var result = await otpService.ResendOtpAsync(token, HttpContext.Connection.RemoteIpAddress?.ToString(), cancellationToken);
        if (result.Succeeded && result.PlaintextOtpForSending is not null)
        {
            if (!string.IsNullOrWhiteSpace(challenge.TargetData))
            {
                using var doc = JsonDocument.Parse(challenge.TargetData);
                var fullName = doc.RootElement.GetProperty("FullName").GetString() ?? "Reader";
                var emailResult = await emailSender.SendRegistrationOtpAsync(challenge.Email, fullName, result.PlaintextOtpForSending, challenge.CorrelationToken, cancellationToken);
                if (!emailResult.AcceptedByProvider)
                {
                    TempData["Error"] = "Unable to dispatch verification email at this time. Please try again shortly.";
                }
                else
                {
                    TempData["Success"] = "A new verification code has been dispatched to your email.";
                }
            }
            else if (!string.IsNullOrEmpty(challenge.UserId))
            {
                var existingUser = await userManager.FindByIdAsync(challenge.UserId);
                if (existingUser is not null && !existingUser.EmailConfirmed)
                {
                    var member = await db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.UserId == existingUser.Id, cancellationToken);
                    var fullName = member?.FullName ?? existingUser.UserName ?? "Reader";
                    var emailResult = await emailSender.SendRegistrationOtpAsync(existingUser.Email!, fullName, result.PlaintextOtpForSending, challenge.CorrelationToken, cancellationToken);
                    if (!emailResult.AcceptedByProvider)
                    {
                        TempData["Error"] = "Unable to dispatch verification email at this time. Please try again shortly.";
                    }
                    else
                    {
                        TempData["Success"] = "A new verification code has been dispatched to your email.";
                    }
                }
                else
                {
                    TempData["Success"] = "A new verification code has been dispatched to your email.";
                }
            }
            else
            {
                TempData["Success"] = "A new verification code has been dispatched to your email.";
            }
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(VerifyEmailOtp), new { token });
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResendEmailConfirmation() => View(new ResendEmailConfirmationViewModel());

    [HttpPost, AllowAnonymous]
    [EnableRateLimiting("email-confirmation")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        var normalizedEmail = model.Email.Trim();
        var user = await userManager.FindByEmailAsync(normalizedEmail);
        var isEligibleUnconfirmedUser = user is not null && !user.EmailConfirmed;

        // Anti-enumeration: create a challenge regardless of whether the account exists or is already confirmed
        var challengeResult = await otpService.CreateChallengeAsync(
            normalizedEmail,
            OtpPurpose.Registration,
            userId: isEligibleUnconfirmedUser ? user!.Id : null,
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            cancellationToken: cancellationToken);

        if (!challengeResult.Succeeded)
        {
            ModelState.AddModelError(string.Empty, challengeResult.ErrorMessage ?? "Please wait before requesting another verification code.");
            return View(model);
        }

        if (isEligibleUnconfirmedUser && challengeResult.PlaintextOtpForSending is not null)
        {
            var member = await db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.UserId == user!.Id, cancellationToken);
            var emailResult = await emailSender.SendRegistrationOtpAsync(
                user!.Email!,
                member?.FullName ?? user.UserName ?? "Reader",
                challengeResult.PlaintextOtpForSending,
                challengeResult.CorrelationToken,
                cancellationToken);

            if (!emailResult.AcceptedByProvider)
            {
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE EmailOtpChallenges SET IsConsumed = 1 WHERE CorrelationToken = {challengeResult.CorrelationToken}", cancellationToken);

                await activityLogs.RecordSecurityAsync(user.Id, "EmailVerificationDeliveryFailed", "AccountRegistration",
                    $"SMTP delivery failed: {emailResult.FailureReason}", "Failure", "Error", "User", user.Id, cancellationToken);

                ModelState.AddModelError(string.Empty, "We are currently experiencing a temporary issue dispatching emails. Please try again shortly or contact the library helpdesk.");
                return View(model);
            }

            await activityLogs.RecordSecurityAsync(user.Id, "EmailVerificationResent", "AccountRegistration",
                "Verification OTP re-dispatched for unconfirmed account.", "Success", "Information", "User", user.Id, cancellationToken);
        }
        else
        {
            if (!emailSender.IsConfigured)
            {
                ModelState.AddModelError(string.Empty, "We are currently experiencing a temporary issue dispatching emails. Please try again shortly or contact the library helpdesk.");
                return View(model);
            }

            await activityLogs.RecordSecurityAsync(user?.Id, "EmailVerificationResendIgnored", "AccountRegistration",
                "Verification resend requested for non-existent or already confirmed account.", "Ignored", "Information",
                user is not null ? "User" : null, user?.Id, cancellationToken);
        }

        return RedirectToAction(nameof(VerifyEmailOtp), new { token = challengeResult.CorrelationToken });
    }

    [AllowAnonymous]
    public IActionResult EmailVerificationSuccess() => View();

    #endregion

    #region Phase 2: Forgot Password through Email OTP

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost, AllowAnonymous]
    [EnableRateLimiting("password-recovery")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await userManager.FindByEmailAsync(model.Email.Trim());
        string? targetUserId = user?.Id;

        // Anti-enumeration: generate challenge either way
        var challengeResult = await otpService.CreateChallengeAsync(
            model.Email.Trim(),
            OtpPurpose.PasswordRecovery,
            userId: targetUserId,
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            cancellationToken: cancellationToken);

        if (!challengeResult.Succeeded)
        {
            ModelState.AddModelError(string.Empty, challengeResult.ErrorMessage ?? "Please wait before requesting another recovery code.");
            return View(model);
        }

        if (user is not null && challengeResult.PlaintextOtpForSending is not null)
        {
            var member = await db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.UserId == user.Id, cancellationToken);
            var emailResult = await emailSender.SendPasswordResetOtpAsync(
                user.Email!,
                member?.FullName ?? user.UserName ?? "Reader",
                challengeResult.PlaintextOtpForSending,
                challengeResult.CorrelationToken,
                cancellationToken);

            if (!emailResult.AcceptedByProvider)
            {
                // Invalidate challenge immediately to prevent orphaned challenge
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE EmailOtpChallenges SET IsConsumed = 1 WHERE CorrelationToken = {challengeResult.CorrelationToken}", cancellationToken);

                await activityLogs.RecordSecurityAsync(user.Id, "PasswordRecoveryDeliveryFailed", "PasswordRecovery",
                    $"SMTP delivery failed: {emailResult.FailureReason}", "Failure", "Error", "User", user.Id, cancellationToken);

                ModelState.AddModelError(string.Empty, "We are currently experiencing a temporary issue dispatching emails. Please try again shortly or contact the library helpdesk.");
                return View(model);
            }

            await activityLogs.RecordSecurityAsync(user.Id, "PasswordRecoveryOtpIssued", "PasswordRecovery",
                "Password recovery OTP dispatched successfully via SMTP.", "Success", "Information", "User", user.Id, cancellationToken);
        }
        else
        {
            if (!emailSender.IsConfigured)
            {
                ModelState.AddModelError(string.Empty, "We are currently experiencing a temporary issue dispatching emails. Please try again shortly or contact the library helpdesk.");
                return View(model);
            }

            await activityLogs.RecordSecurityAsync(null, "PasswordRecoveryOtpRequested", "PasswordRecovery",
                "Password recovery requested for non-existent account.", "Ignored", "Information", cancellationToken: cancellationToken);
        }

        return RedirectToAction(nameof(VerifyRecoveryOtp), new { token = challengeResult.CorrelationToken });
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> VerifyRecoveryOtp(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return RedirectToAction(nameof(ForgotPassword));

        var challenge = await otpService.GetChallengeByTokenAsync(token);
        if (challenge is null || challenge.IsConsumed || challenge.Purpose != OtpPurpose.PasswordRecovery)
        {
            TempData["Error"] = "Recovery session expired or invalid. Please start again.";
            return RedirectToAction(nameof(ForgotPassword));
        }

        return View(new VerifyRecoveryOtpViewModel
        {
            CorrelationToken = token,
            MaskedEmail = MaskEmail(challenge.Email),
            CooldownSeconds = Math.Max(0, (int)Math.Ceiling((challenge.LastSentAtUtc.AddSeconds(60) - DateTime.UtcNow).TotalSeconds))
        });
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyRecoveryOtp(VerifyRecoveryOtpViewModel model, CancellationToken cancellationToken)
    {
        var challenge = await otpService.GetChallengeByTokenAsync(model.CorrelationToken, cancellationToken);
        if (challenge is null || challenge.IsConsumed || challenge.Purpose != OtpPurpose.PasswordRecovery)
        {
            ModelState.AddModelError(string.Empty, "Recovery session expired. Please start again.");
            return View(model);
        }

        var result = await otpService.VerifyOtpAsync(model.CorrelationToken, model.OtpCode, cancellationToken);
        if (!result.Succeeded)
        {
            await activityLogs.RecordSecurityAsync(challenge.UserId, "RecoveryOtpFailed", "PasswordRecovery",
                result.ErrorMessage ?? "Invalid recovery OTP.", "Failure", "Warning", "User", challenge.UserId, cancellationToken);
            ModelState.AddModelError(nameof(model.OtpCode), result.ErrorMessage ?? "Invalid code.");
            model.MaskedEmail = MaskEmail(challenge.Email);
            return View(model);
        }

        if (challenge.UserId is null)
        {
            // Anonymous anti-enumeration case: direct to success anyway
            return RedirectToAction(nameof(PasswordResetSuccess));
        }

        var user = await userManager.FindByIdAsync(challenge.UserId);
        if (user is null) return RedirectToAction(nameof(PasswordResetSuccess));

        // Generate Identity reset token on server side
        var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);

        // Package and encrypt recovery authorization ticket using Data Protection
        var recoveryPayload = JsonSerializer.Serialize(new
        {
            UserId = user.Id,
            ResetToken = resetToken,
            ChallengeId = challenge.Id,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(10)
        });
        var authTicket = _recoveryProtector.Protect(recoveryPayload);

        return RedirectToAction(nameof(SetNewPassword), new { auth = authTicket });
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendRecoveryOtp(string token, CancellationToken cancellationToken)
    {
        var challenge = await otpService.GetChallengeByTokenAsync(token, cancellationToken);
        if (challenge is null || challenge.Purpose != OtpPurpose.PasswordRecovery)
        {
            TempData["Error"] = "Session expired.";
            return RedirectToAction(nameof(ForgotPassword));
        }

        var result = await otpService.ResendOtpAsync(token, HttpContext.Connection.RemoteIpAddress?.ToString(), cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(VerifyRecoveryOtp), new { token });
        }

        if (result.PlaintextOtpForSending is not null && challenge.UserId is not null)
        {
            var user = await userManager.FindByIdAsync(challenge.UserId);
            var emailResult = await emailSender.SendPasswordResetOtpAsync(
                challenge.Email,
                user?.UserName ?? "Reader",
                result.PlaintextOtpForSending,
                challenge.CorrelationToken,
                cancellationToken);

            if (!emailResult.AcceptedByProvider)
            {
                TempData["Error"] = "We are currently experiencing an issue dispatching emails. Please try again shortly.";
                return RedirectToAction(nameof(VerifyRecoveryOtp), new { token });
            }

            TempData["Success"] = "A fresh recovery code has been sent.";
        }
        else
        {
            if (!emailSender.IsConfigured)
            {
                TempData["Error"] = "We are currently experiencing an issue dispatching emails. Please try again shortly.";
                return RedirectToAction(nameof(VerifyRecoveryOtp), new { token });
            }

            TempData["Success"] = "If an eligible account exists, a code was sent.";
        }

        return RedirectToAction(nameof(VerifyRecoveryOtp), new { token });
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult SetNewPassword(string auth)
    {
        if (string.IsNullOrWhiteSpace(auth))
        {
            return RedirectToAction(nameof(ForgotPassword));
        }

        try
        {
            var json = _recoveryProtector.Unprotect(auth);
            using var doc = JsonDocument.Parse(json);
            var expires = doc.RootElement.GetProperty("ExpiresAtUtc").GetDateTime();
            if (DateTime.UtcNow > expires)
            {
                TempData["Error"] = "Password reset authorization has expired. Please request a new recovery code.";
                return RedirectToAction(nameof(ForgotPassword));
            }

            return View(new SetNewPasswordViewModel { AuthToken = auth });
        }
        catch
        {
            TempData["Error"] = "Invalid or tampered password reset authorization. Please try again.";
            return RedirectToAction(nameof(ForgotPassword));
        }
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetNewPassword(SetNewPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        string userId;
        string resetToken;
        int challengeId;
        try
        {
            var json = _recoveryProtector.Unprotect(model.AuthToken);
            using var doc = JsonDocument.Parse(json);
            var expires = doc.RootElement.GetProperty("ExpiresAtUtc").GetDateTime();
            if (DateTime.UtcNow > expires)
            {
                ModelState.AddModelError(string.Empty, "Password recovery authorization has expired. Please request a new recovery code.");
                return View(model);
            }
            userId = doc.RootElement.GetProperty("UserId").GetString()!;
            resetToken = doc.RootElement.GetProperty("ResetToken").GetString()!;
            challengeId = doc.RootElement.GetProperty("ChallengeId").GetInt32();
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Invalid or expired password reset authorization.");
            return View(model);
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return RedirectToAction(nameof(PasswordResetSuccess));
        }

        var resetResult = await userManager.ResetPasswordAsync(user, resetToken, model.NewPassword);
        if (!resetResult.Succeeded)
        {
            foreach (var err in resetResult.Errors) ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
        }

        // Single-use authorization: Invalidate any remaining recovery challenges
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE EmailOtpChallenges SET IsConsumed = 1 WHERE UserId = {user.Id} AND Purpose = {(int)OtpPurpose.PasswordRecovery}", cancellationToken);

        await userManager.UpdateSecurityStampAsync(user);
        await sessionTracking.RevokeAllSessionsAsync(user.Id, cancellationToken);

        await emailSender.SendSecurityNotificationAsync(user.Email!, user.UserName ?? "Reader",
            "Password Changed Successfully",
            "Your Shelfwise account password was successfully updated via email OTP recovery.", cancellationToken);

        await activityLogs.RecordSecurityAsync(user.Id, "PasswordResetCompleted", "PasswordRecovery",
            "Password reset completed via OTP recovery.", "Success", "Information", "User", user.Id, cancellationToken);

        return RedirectToAction(nameof(PasswordResetSuccess));
    }

    [AllowAnonymous]
    public IActionResult PasswordResetSuccess() => View();

    #endregion

    #region Google External Authentication (Phase 3)

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public IActionResult ExternalLogin(string provider, string? returnUrl = null)
    {
        if (!IsGoogleConfigured || !string.Equals(provider, "Google", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Google authentication is not configured on this server.";
            return RedirectToAction(nameof(Login));
        }

        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
        var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        return Challenge(properties, provider);
    }

    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        if (remoteError is not null)
        {
            TempData["Error"] = $"Error from external authentication provider: {remoteError}";
            return RedirectToAction(nameof(Login));
        }

        var info = await signInManager.GetExternalLoginInfoAsync();
        if (info is null)
        {
            TempData["Error"] = "Could not retrieve external authentication information. The sign-in session may have timed out.";
            return RedirectToAction(nameof(Login));
        }

        // 1. Try external login sign-in
        var signInResult = await signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
        if (signInResult.Succeeded)
        {
            var user = await userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
            if (user is not null)
            {
                var member = await db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.UserId == user.Id);
                if (member is { IsActive: false } || !user.IsActive)
                {
                    await signInManager.SignOutAsync();
                    ModelState.AddModelError(string.Empty, "This member account has been deactivated. Please contact the administrator.");
                    return View("Login", new LoginViewModel { IsGoogleConfigured = IsGoogleConfigured });
                }

                var session = await sessionTracking.CreateSessionAsync(user.Id, HttpContext);
                await signInManager.SignInWithClaimsAsync(user, isPersistent: false, new[]
                {
                    new Claim(SessionTrackingService.SessionClaimType, session.Id)
                });

                await activityLogs.RecordAsync(user.Id, "ExternalLoginSucceeded", "Authentication",
                    $"Signed in via {info.ProviderDisplayName ?? info.LoginProvider}.",
                    entityType: "User", entityReference: user.Id, securityEvent: true);

                if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl!);
                return RedirectToAction("Index", "Dashboard");
            }
        }

        if (signInResult.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "This account is locked. Please try again in 15 minutes.");
            return View("Login", new LoginViewModel { IsGoogleConfigured = IsGoogleConfigured });
        }

        // 2. Not previously linked: inspect external claims
        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        var name = info.Principal.FindFirstValue(ClaimTypes.Name) ??
                   info.Principal.FindFirstValue("name") ??
                   email?.Split('@')[0] ?? "Reader";

        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["Error"] = "Google did not provide an email address. A valid email address is required for Shelfwise membership.";
            return RedirectToAction(nameof(Login));
        }

        // Check if an existing Shelfwise user has this email
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            var emailVerifiedClaim = info.Principal.FindFirst("email_verified")?.Value;
            var isEmailVerified = string.Equals(emailVerifiedClaim, "true", StringComparison.OrdinalIgnoreCase);

            if (isEmailVerified || existingUser.EmailConfirmed)
            {
                var addLogin = await userManager.AddLoginAsync(existingUser, info);
                if (addLogin.Succeeded)
                {
                    if (!existingUser.EmailConfirmed)
                    {
                        existingUser.EmailConfirmed = true;
                        await userManager.UpdateAsync(existingUser);
                    }

                    var session = await sessionTracking.CreateSessionAsync(existingUser.Id, HttpContext);
                    await signInManager.SignInWithClaimsAsync(existingUser, isPersistent: false, new[]
                    {
                        new Claim(SessionTrackingService.SessionClaimType, session.Id)
                    });

                    await activityLogs.RecordAsync(existingUser.Id, "ExternalLoginLinked", "Authentication",
                        $"Connected {info.ProviderDisplayName ?? info.LoginProvider} to existing account and signed in.",
                        entityType: "User", entityReference: existingUser.Id, securityEvent: true);

                    TempData["Success"] = "Your Google account has been connected to your existing Shelfwise profile.";
                    if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl!);
                    return RedirectToAction("Index", "Dashboard");
                }
            }

            TempData["Error"] = "An account with this email already exists, but linking could not be completed automatically. Please sign in with your password and connect Google from Account Security.";
            return RedirectToAction(nameof(Login));
        }

        // 3. New user registration via Google: present confirmation view
        return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel
        {
            Email = email,
            FullName = name,
            ReturnUrl = returnUrl,
            LoginProvider = info.ProviderDisplayName ?? info.LoginProvider
        });
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        var info = await signInManager.GetExternalLoginInfoAsync();
        if (info is null)
        {
            TempData["Error"] = "External authentication information was lost. Please restart sign-in.";
            return RedirectToAction(nameof(Login));
        }

        var existingUser = await userManager.FindByEmailAsync(model.Email.Trim());
        if (existingUser is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
            return View(model);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            PhoneNumber = model.PhoneNumber?.Trim(),
            EmailConfirmed = true,
            IsActive = true
        };

        var createResult = await userManager.CreateAsync(user);
        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            foreach (var err in createResult.Errors) ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
        }

        // Strict role security: Member role only
        var roleResult = await userManager.AddToRoleAsync(user, "Member");
        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            foreach (var err in roleResult.Errors) ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
        }

        db.Members.Add(new Member
        {
            UserId = user.Id,
            FullName = model.FullName.Trim(),
            PhoneNumber = model.PhoneNumber?.Trim(),
            Address = model.Address?.Trim(),
            RegisteredAtUtc = DateTime.UtcNow,
            IsActive = true
        });
        await db.SaveChangesAsync(cancellationToken);

        var addLoginResult = await userManager.AddLoginAsync(user, info);
        if (!addLoginResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            foreach (var err in addLoginResult.Errors) ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
        }

        await transaction.CommitAsync(cancellationToken);

        var session = await sessionTracking.CreateSessionAsync(user.Id, HttpContext, cancellationToken);
        await signInManager.SignInWithClaimsAsync(user, isPersistent: false, new[]
        {
            new Claim(SessionTrackingService.SessionClaimType, session.Id)
        });

        await activityLogs.RecordAsync(user.Id, "AccountRegisteredExternal", "Authentication",
            $"Created reader account via {info.ProviderDisplayName ?? info.LoginProvider}.",
            entityType: "User", entityReference: user.Id, securityEvent: true, cancellationToken: cancellationToken);

        TempData["Success"] = "Welcome to Shelfwise! Your reader account has been created successfully with Google.";
        if (Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl!);
        return RedirectToAction("Index", "Dashboard");
    }

    #endregion

    #region Phase 5: Account Security Dashboard, Sessions, & Recovery Codes

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> AccountSecurity(CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        var member = await db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.UserId == user.Id, cancellationToken);
        var logins = await userManager.GetLoginsAsync(user);
        var hasPassword = await userManager.HasPasswordAsync(user);
        var googleLogin = logins.FirstOrDefault(l => string.Equals(l.LoginProvider, "Google", StringComparison.OrdinalIgnoreCase));

        var activeSessions = await sessionTracking.GetActiveSessionsAsync(user.Id, User.FindFirstValue(SessionTrackingService.SessionClaimType), cancellationToken);
        var unusedRecoveryCodes = await userManager.CountRecoveryCodesAsync(user);

        var model = new AccountSecurityViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = member?.FullName ?? user.UserName ?? "Reader",
            CreatedAtUtc = member?.RegisteredAtUtc ?? DateTime.UtcNow,
            EmailConfirmed = user.EmailConfirmed,
            HasPassword = hasPassword,
            TwoFactorEnabled = user.TwoFactorEnabled,
            ActiveSessionsCount = activeSessions.Count,
            UnusedRecoveryCodesCount = unusedRecoveryCodes,
            IsGoogleLinked = googleLogin is not null,
            GoogleEmail = googleLogin?.ProviderDisplayName ?? googleLogin?.ProviderKey,
            IsGoogleConfigured = IsGoogleConfigured,
            IsSmtpConfigured = !string.IsNullOrWhiteSpace(configuration["Email:SmtpHost"]),
            CurrentLogins = logins
        };

        return View(model);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ActiveSessions(CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null) return RedirectToAction(nameof(Login));

        var currentSessionId = User.FindFirstValue(SessionTrackingService.SessionClaimType);
        var sessions = await sessionTracking.GetActiveSessionsAsync(userId, currentSessionId, cancellationToken);

        return View(new ActiveSessionsViewModel
        {
            Sessions = sessions,
            CurrentSessionId = currentSessionId
        });
    }

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeSession(string sessionId, CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null) return RedirectToAction(nameof(Login));

        var currentSessionId = User.FindFirstValue(SessionTrackingService.SessionClaimType);
        await sessionTracking.RevokeSessionAsync(sessionId, userId, isAdmin: false, cancellationToken);

        await activityLogs.RecordSecurityAsync(userId, "SessionRevoked", "AccountSecurity",
            $"User revoked session {sessionId[..8]}...", "Success", "Information", "Session", sessionId, cancellationToken);

        if (sessionId == currentSessionId)
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login), new { reason = "session_revoked" });
        }

        TempData["Success"] = "Session revoked successfully.";
        return RedirectToAction(nameof(ActiveSessions));
    }

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeOtherSessions(CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(User);
        var currentSessionId = User.FindFirstValue(SessionTrackingService.SessionClaimType);
        if (userId is null || currentSessionId is null) return RedirectToAction(nameof(Login));

        var count = await sessionTracking.RevokeOtherSessionsAsync(currentSessionId, userId, cancellationToken);
        await activityLogs.RecordSecurityAsync(userId, "OtherSessionsRevoked", "AccountSecurity",
            $"User revoked all ({count}) other active sessions.", "Success", "Information", "User", userId, cancellationToken);

        TempData["Success"] = $"Logged out of {count} other active session(s).";
        return RedirectToAction(nameof(ActiveSessions));
    }

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeAllSessions(CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null) return RedirectToAction(nameof(Login));

        await sessionTracking.RevokeAllSessionsAsync(userId, cancellationToken);
        await activityLogs.RecordSecurityAsync(userId, "AllSessionsRevoked", "AccountSecurity",
            "User revoked all active sessions.", "Success", "Information", "User", userId, cancellationToken);

        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login), new { reason = "session_revoked" });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> SecurityActivity(int page = 1, CancellationToken cancellationToken = default)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null) return RedirectToAction(nameof(Login));

        const int pageSize = 20;
        var query = db.SecurityAuditLogs.AsNoTracking()
            .Where(log => log.UserId == userId || log.EntityReference == userId)
            .OrderByDescending(log => log.CreatedAtUtc);

        var total = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var logs = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;
        return View(logs);
    }

    [Authorize]
    [HttpGet]
    public IActionResult EnableTwoFactor() => View(new EnableTwoFactorViewModel());

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnableTwoFactor(EnableTwoFactorViewModel model, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        if (!await userManager.CheckPasswordAsync(user, model.CurrentPassword))
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Incorrect password.");
            return View(model);
        }

        user.TwoFactorEnabled = true;
        await userManager.UpdateAsync(user);

        // Generate native ASP.NET Core Identity recovery codes (10 single-use codes)
        var codes = await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

        await activityLogs.RecordSecurityAsync(user.Id, "TwoFactorEnabled", "AccountSecurity",
            "User enabled two-factor authentication and generated recovery codes.", "Success", "Information", "User", user.Id, cancellationToken);

        await emailSender.SendSecurityNotificationAsync(user.Email!, user.UserName ?? "Reader",
            "Two-Factor Authentication Enabled",
            "Two-factor authentication has been activated on your Shelfwise account. Your account is now protected with secondary email verification.", cancellationToken);

        model.GeneratedRecoveryCodes = codes?.ToList() ?? new List<string>();
        return View("RecoveryCodesDisplay", model);
    }

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DisableTwoFactor(string password, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            TempData["Error"] = "Incorrect password. 2FA was not disabled.";
            return RedirectToAction(nameof(AccountSecurity));
        }

        user.TwoFactorEnabled = false;
        await userManager.UpdateAsync(user);
        await userManager.UpdateSecurityStampAsync(user);

        await activityLogs.RecordSecurityAsync(user.Id, "TwoFactorDisabled", "AccountSecurity",
            "User disabled two-factor authentication.", "Success", "Warning", "User", user.Id, cancellationToken);

        await emailSender.SendSecurityNotificationAsync(user.Email!, user.UserName ?? "Reader",
            "Two-Factor Authentication Disabled",
            "Two-factor authentication has been disabled on your Shelfwise account.", cancellationToken);

        TempData["Success"] = "Two-factor authentication has been disabled.";
        return RedirectToAction(nameof(AccountSecurity));
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangeEmail() => View(new ChangeEmailViewModel { CurrentEmail = User.FindFirstValue(ClaimTypes.Email) ?? "" });

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeEmail(ChangeEmailViewModel model, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        if (!await userManager.CheckPasswordAsync(user, model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Incorrect password.");
            return View(model);
        }

        var newEmail = model.NewEmail.Trim().ToLowerInvariant();
        if (string.Equals(newEmail, user.Email, StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(model.NewEmail), "New email address must be different from current email.");
            return View(model);
        }

        var existingWithNew = await userManager.FindByEmailAsync(newEmail);
        if (existingWithNew is not null)
        {
            ModelState.AddModelError(nameof(model.NewEmail), "An account with this email address already exists.");
            return View(model);
        }

        var challenge = await otpService.CreateChallengeAsync(newEmail, OtpPurpose.EmailChange, user.Id,
            targetData: newEmail, ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(), cancellationToken: cancellationToken);

        if (challenge.Succeeded && challenge.PlaintextOtpForSending is not null)
        {
            await emailSender.SendEmailChangeOtpAsync(newEmail, user.UserName ?? "Reader", challenge.PlaintextOtpForSending, cancellationToken);
            TempData["Info"] = $"A verification code has been dispatched to {newEmail}. Enter it below to complete the update.";
            return RedirectToAction(nameof(VerifyEmailChangeOtp), new { token = challenge.CorrelationToken });
        }

        ModelState.AddModelError(string.Empty, challenge.ErrorMessage ?? "Could not initiate email change.");
        return View(model);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> VerifyEmailChangeOtp(string token)
    {
        var challenge = await otpService.GetChallengeByTokenAsync(token);
        if (challenge is null || challenge.IsConsumed || challenge.Purpose != OtpPurpose.EmailChange)
        {
            TempData["Error"] = "Email change session expired.";
            return RedirectToAction(nameof(AccountSecurity));
        }

        return View(new VerifyEmailOtpViewModel
        {
            CorrelationToken = token,
            Email = challenge.Email,
            CooldownSeconds = Math.Max(0, (int)Math.Ceiling((challenge.LastSentAtUtc.AddSeconds(60) - DateTime.UtcNow).TotalSeconds))
        });
    }

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyEmailChangeOtp(VerifyEmailOtpViewModel model, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        var challenge = await otpService.GetChallengeByTokenAsync(model.CorrelationToken, cancellationToken);
        if (challenge is null || challenge.IsConsumed || challenge.Purpose != OtpPurpose.EmailChange || challenge.UserId != user.Id)
        {
            ModelState.AddModelError(string.Empty, "Verification session expired.");
            return View(model);
        }

        var result = await otpService.VerifyOtpAsync(model.CorrelationToken, model.OtpCode, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(nameof(model.OtpCode), result.ErrorMessage ?? "Invalid code.");
            model.Email = challenge.Email;
            return View(model);
        }

        var oldEmail = user.Email!;
        var newEmail = challenge.TargetData!;

        user.Email = newEmail;
        user.UserName = newEmail;
        user.NormalizedEmail = newEmail.ToUpperInvariant();
        user.NormalizedUserName = newEmail.ToUpperInvariant();
        user.EmailConfirmed = true;

        await userManager.UpdateAsync(user);
        await userManager.UpdateSecurityStampAsync(user);
        await signInManager.RefreshSignInAsync(user);

        await emailSender.SendSecurityNotificationAsync(oldEmail, user.UserName,
            "Security Notice: Email Address Changed",
            $"The email address for your Shelfwise account was changed from {oldEmail} to {newEmail}.", cancellationToken);

        await activityLogs.RecordSecurityAsync(user.Id, "EmailAddressChanged", "AccountSecurity",
            $"User updated email address from {oldEmail} to {newEmail}.", "Success", "Information", "User", user.Id, cancellationToken);

        TempData["Success"] = "Your email address has been successfully updated!";
        return RedirectToAction(nameof(AccountSecurity));
    }

    #endregion

    #region Google Account Linking / Unlinking

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult LinkGoogle()
    {
        if (!IsGoogleConfigured)
        {
            TempData["Error"] = "Google authentication is not configured on this server.";
            return RedirectToAction(nameof(AccountSecurity));
        }

        var redirectUrl = Url.Action(nameof(LinkGoogleCallback), "Account");
        var properties = signInManager.ConfigureExternalAuthenticationProperties("Google", redirectUrl, userManager.GetUserId(User));
        return Challenge(properties, "Google");
    }

    [HttpGet, Authorize]
    public async Task<IActionResult> LinkGoogleCallback(CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        var info = await signInManager.GetExternalLoginInfoAsync(user.Id);
        if (info is null)
        {
            TempData["Error"] = "Google account linking was cancelled or timed out.";
            return RedirectToAction(nameof(AccountSecurity));
        }

        var existingUserWithLogin = await userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
        if (existingUserWithLogin is not null && existingUserWithLogin.Id != user.Id)
        {
            TempData["Error"] = "This Google account is already linked to another Shelfwise member account.";
            return RedirectToAction(nameof(AccountSecurity));
        }

        var result = await userManager.AddLoginAsync(user, info);
        if (result.Succeeded)
        {
            await activityLogs.RecordAsync(user.Id, "GoogleLinked", "AccountSecurity",
                "Connected Google authentication to your account.", entityType: "User", entityReference: user.Id,
                securityEvent: true, cancellationToken: cancellationToken);

            if (user.Email is not null)
            {
                await emailSender.SendSecurityNotificationAsync(user.Email, user.UserName ?? "Reader",
                    "Google Account Connected",
                    "Your Google account was successfully connected to your Shelfwise profile.", cancellationToken);
            }

            TempData["Success"] = "Your Google account has been connected successfully!";
        }
        else
        {
            TempData["Error"] = "Failed to connect Google account: " + string.Join("; ", result.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(AccountSecurity));
    }

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnlinkGoogle(CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        var hasPassword = await userManager.HasPasswordAsync(user);
        var logins = await userManager.GetLoginsAsync(user);

        if (!hasPassword && logins.Count <= 1)
        {
            TempData["Error"] = "You cannot disconnect Google because it is your only sign-in method. Please set a password first.";
            return RedirectToAction(nameof(AccountSecurity));
        }

        var googleLogin = logins.FirstOrDefault(l => string.Equals(l.LoginProvider, "Google", StringComparison.OrdinalIgnoreCase));
        if (googleLogin is null)
        {
            TempData["Error"] = "Google account is not linked.";
            return RedirectToAction(nameof(AccountSecurity));
        }

        var result = await userManager.RemoveLoginAsync(user, googleLogin.LoginProvider, googleLogin.ProviderKey);
        if (result.Succeeded)
        {
            await signInManager.RefreshSignInAsync(user);
            await activityLogs.RecordAsync(user.Id, "GoogleUnlinked", "AccountSecurity",
                "Disconnected Google authentication from your account.", entityType: "User", entityReference: user.Id,
                securityEvent: true, cancellationToken: cancellationToken);

            if (user.Email is not null)
            {
                await emailSender.SendSecurityNotificationAsync(user.Email, user.UserName ?? "Reader",
                    "Google Account Disconnected",
                    "Your Google account was disconnected from your Shelfwise profile.", cancellationToken);
            }

            TempData["Success"] = "Google account disconnected successfully.";
        }
        else
        {
            TempData["Error"] = "Could not disconnect Google: " + string.Join("; ", result.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(AccountSecurity));
    }

    #endregion

    #region Passwords & Settings

    [Authorize]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await userManager.UpdateSecurityStampAsync(user);
        await signInManager.RefreshSignInAsync(user);
        await sessionTracking.RevokeOtherSessionsAsync(User.FindFirstValue(SessionTrackingService.SessionClaimType) ?? "", user.Id, cancellationToken);

        await activityLogs.RecordAsync(user.Id, "PasswordChanged", "PasswordRecovery",
            "You changed your password.", entityType: "User", entityReference: user.Id,
            securityEvent: true, cancellationToken: cancellationToken);

        if (user.Email is not null)
        {
            await emailSender.SendSecurityNotificationAsync(user.Email, user.UserName ?? "Reader",
                "Password Changed",
                "Your Shelfwise account password was changed.", cancellationToken);
        }

        TempData["Success"] = "Your password has been changed successfully.";
        return RedirectToAction(nameof(AccountSecurity));
    }

    [HttpGet, Authorize]
    public async Task<IActionResult> SetPassword()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        if (await userManager.HasPasswordAsync(user))
            return RedirectToAction(nameof(ChangePassword));

        return View(new SetPasswordViewModel());
    }

    [HttpPost, Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPassword(SetPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction(nameof(Login));

        var result = await userManager.AddPasswordAsync(user, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await userManager.UpdateSecurityStampAsync(user);
        await signInManager.RefreshSignInAsync(user);
        await activityLogs.RecordAsync(user.Id, "PasswordSet", "AccountSecurity",
            "You set a local password for your account.", entityType: "User", entityReference: user.Id,
            securityEvent: true, cancellationToken: cancellationToken);

        if (user.Email is not null)
        {
            await emailSender.SendSecurityNotificationAsync(user.Email, user.UserName ?? "Reader",
                "Password Created",
                "A password has been established for your Shelfwise account.", cancellationToken);
        }

        TempData["Success"] = "Password set successfully! You can now log in using either email/password or Google.";
        return RedirectToAction(nameof(AccountSecurity));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    #endregion

    #region Helper Methods

    private static string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2 || parts[0].Length <= 2) return "***@***.***";
        return $"{parts[0][0]}***{parts[0][^1]}@{parts[1]}";
    }

    private static List<string> GenerateBackupCodes(int count)
    {
        const string chars = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ"; // Base32 unambiguous
        var list = new List<string>(count);
        for (var i = 0; i < count; i++)
        {
            var codeChars = new char[8];
            for (var j = 0; j < 8; j++)
            {
                codeChars[j] = chars[RandomNumberGenerator.GetInt32(chars.Length)];
            }
            list.Add(new string(codeChars));
        }
        return list;
    }

    private static string ComputeHashString(string value)
    {
        using var sha = SHA256.Create();
        return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(value)));
    }

    #endregion
}
