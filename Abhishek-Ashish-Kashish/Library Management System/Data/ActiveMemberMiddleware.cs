using System.Security.Claims;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data;

public sealed class ActiveMemberMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context,
        ApplicationDbContext db,
        SignInManager<ApplicationUser> signInManager,
        ISessionTrackingService sessionTracking)
    {
        var path = context.Request.Path;
        if (path.StartsWithSegments("/Account/Login", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWithSegments("/Account/Logout", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWithSegments("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWithSegments("/css", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWithSegments("/js", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWithSegments("/lib", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
            {
                await signInManager.SignOutAsync();
                context.Response.Redirect("/Account/Login");
                return;
            }

            var sessionId = context.User.FindFirstValue(SessionTrackingService.SessionClaimType);
            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                var isSessionValid = await sessionTracking.IsSessionValidAsync(sessionId, userId, context.RequestAborted);
                if (!isSessionValid)
                {
                    await signInManager.SignOutAsync();
                    context.Response.Redirect("/Account/Login?reason=session_revoked");
                    return;
                }
            }

            var isActive = await db.Users.AsNoTracking()
                .AnyAsync(user => user.Id == userId && user.IsActive, context.RequestAborted);
            if (isActive && context.User.IsInRole("Member"))
            {
                isActive = await db.Members.AsNoTracking()
                    .AnyAsync(member => member.UserId == userId && member.IsActive, context.RequestAborted);
            }
            if (!isActive)
            {
                await signInManager.SignOutAsync();
                context.Response.Redirect("/Account/Login?reason=inactive");
                return;
            }
        }
        await next(context);
    }
}
