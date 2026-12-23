using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Members;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Endpoints;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/account");

        group.MapPost("/login", async (
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] string? rememberMe,
            [FromForm] string? returnUrl,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = await userManager.FindByEmailAsync(email.Trim());
            if (user is null)
            {
                return Results.Redirect($"/login?error=Invalid+email+or+password.");
            }

            var isPersistent = string.Equals(rememberMe, "on", StringComparison.OrdinalIgnoreCase)
                || string.Equals(rememberMe, "true", StringComparison.OrdinalIgnoreCase);

            var result = await signInManager.PasswordSignInAsync(user, password, isPersistent, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                var msg = result.IsLockedOut
                    ? "Account+is+temporarily+locked.+Please+try+again+later."
                    : "Invalid+email+or+password.";
                return Results.Redirect($"/login?error={msg}");
            }

            var target = !string.IsNullOrWhiteSpace(returnUrl) && returnUrl.StartsWith('/') && !returnUrl.StartsWith("//")
                ? returnUrl
                : "/";

            return Results.Redirect(target);
        }).DisableAntiforgery();

        group.MapPost("/register", async (
            [FromForm] string fullName,
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] string? phone,
            [FromForm] string? address,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IMemberService memberService) =>
        {
            var trimmedEmail = email.Trim().ToLowerInvariant();
            if (await userManager.FindByEmailAsync(trimmedEmail) is not null)
            {
                return Results.Redirect("/login?tab=register&error=An+account+with+this+email+already+exists.");
            }

            var parts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            var firstName = parts.Length > 0 ? parts[0] : "Library";
            var lastName = parts.Length > 1 ? parts[1] : "Member";

            var user = new ApplicationUser
            {
                UserName = trimmedEmail,
                Email = trimmedEmail,
                EmailConfirmed = true,
                FullName = fullName.Trim(),
                IsAdmin = false
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                var error = Uri.EscapeDataString(string.Join(" ", createResult.Errors.Select(e => e.Description)));
                return Results.Redirect($"/login?tab=register&error={error}");
            }

            await userManager.AddToRoleAsync(user, Roles.Member);

            var member = await memberService.CreateAsync(new CreateMemberDto
            {
                FirstName = firstName,
                LastName = lastName,
                Email = trimmedEmail,
                Phone = phone,
                Address = address
            }, user.Id);

            user.MemberId = member.Id;
            await userManager.UpdateAsync(user);

            await signInManager.SignInAsync(user, isPersistent: false);
            return Results.Redirect("/my-loans");
        }).DisableAntiforgery();

        group.MapPost("/logout", async (SignInManager<ApplicationUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.Redirect("/login");
        }).DisableAntiforgery();

        group.MapGet("/logout", async (SignInManager<ApplicationUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.Redirect("/login");
        });

        return endpoints;
    }
}
