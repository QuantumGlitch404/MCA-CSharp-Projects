using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services;

public sealed record ActiveSessionDto(
    string Id,
    string DeviceInfo,
    string? IpAddress,
    DateTime CreatedAtUtc,
    DateTime LastSeenAtUtc,
    bool IsCurrent);

public interface ISessionTrackingService
{
    Task<UserSession> CreateSessionAsync(string userId, HttpContext context, CancellationToken cancellationToken = default);
    Task<bool> IsSessionValidAsync(string sessionId, string userId, CancellationToken cancellationToken = default);
    Task<bool> RevokeSessionAsync(string sessionId, string actorUserId, bool isAdmin = false, CancellationToken cancellationToken = default);
    Task<int> RevokeOtherSessionsAsync(string currentSessionId, string userId, CancellationToken cancellationToken = default);
    Task<int> RevokeAllSessionsAsync(string userId, CancellationToken cancellationToken = default);
    Task<List<ActiveSessionDto>> GetActiveSessionsAsync(string userId, string? currentSessionId, CancellationToken cancellationToken = default);
}

public sealed class SessionTrackingService(ApplicationDbContext db, ILogger<SessionTrackingService> logger) : ISessionTrackingService
{
    public const string SessionClaimType = "ShelfwiseSessionId";
    private static readonly TimeSpan SessionLifespan = TimeSpan.FromDays(14);

    public async Task<UserSession> CreateSessionAsync(string userId, HttpContext context, CancellationToken cancellationToken = default)
    {
        var userAgent = context.Request.Headers.UserAgent.ToString();
        var ip = context.Connection.RemoteIpAddress?.ToString();
        var deviceInfo = ParseUserAgent(userAgent);

        var session = new UserSession
        {
            Id = Guid.NewGuid().ToString("N"),
            UserId = userId,
            CreatedAtUtc = DateTime.UtcNow,
            LastSeenAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.Add(SessionLifespan),
            IpAddress = ip is { Length: > 64 } ? ip[..64] : ip,
            UserAgent = userAgent is { Length: > 500 } ? userAgent[..500] : userAgent,
            DeviceInfo = deviceInfo,
            IsRevoked = false
        };

        db.UserSessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created session {SessionId} for User {UserId} on {Device}", session.Id, userId, deviceInfo);
        return session;
    }

    public async Task<bool> IsSessionValidAsync(string sessionId, string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sessionId) || string.IsNullOrWhiteSpace(userId)) return false;

        var session = await db.UserSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId, cancellationToken);

        if (session is null || session.IsRevoked || session.ExpiresAtUtc < DateTime.UtcNow)
            return false;

        // Throttled heartbeat update (every 5 minutes)
        if (DateTime.UtcNow - session.LastSeenAtUtc > TimeSpan.FromMinutes(5))
        {
            session.LastSeenAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
        }

        return true;
    }

    public async Task<bool> RevokeSessionAsync(string sessionId, string actorUserId, bool isAdmin = false, CancellationToken cancellationToken = default)
    {
        var session = await db.UserSessions.FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);
        if (session is null) return false;

        if (!isAdmin && session.UserId != actorUserId)
        {
            logger.LogWarning("Unauthorized session revocation attempt by User {ActorId} on Session {SessionId}", actorUserId, sessionId);
            return false;
        }

        session.IsRevoked = true;
        session.RevokedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Revoked session {SessionId} for User {UserId}", sessionId, session.UserId);
        return true;
    }

    public async Task<int> RevokeOtherSessionsAsync(string currentSessionId, string userId, CancellationToken cancellationToken = default)
    {
        var otherSessions = await db.UserSessions
            .Where(s => s.UserId == userId && s.Id != currentSessionId && !s.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var session in otherSessions)
        {
            session.IsRevoked = true;
            session.RevokedAtUtc = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Revoked {Count} other sessions for User {UserId}", otherSessions.Count, userId);
        return otherSessions.Count;
    }

    public async Task<int> RevokeAllSessionsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var sessions = await db.UserSessions
            .Where(s => s.UserId == userId && !s.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var session in sessions)
        {
            session.IsRevoked = true;
            session.RevokedAtUtc = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Revoked all ({Count}) sessions for User {UserId}", sessions.Count, userId);
        return sessions.Count;
    }

    public async Task<List<ActiveSessionDto>> GetActiveSessionsAsync(string userId, string? currentSessionId, CancellationToken cancellationToken = default)
    {
        var sessions = await db.UserSessions.AsNoTracking()
            .Where(s => s.UserId == userId && !s.IsRevoked && s.ExpiresAtUtc > DateTime.UtcNow)
            .OrderByDescending(s => s.LastSeenAtUtc)
            .ToListAsync(cancellationToken);

        return sessions.Select(s => new ActiveSessionDto(
            s.Id,
            s.DeviceInfo ?? "Unknown Browser",
            s.IpAddress ?? "Unknown IP",
            s.CreatedAtUtc,
            s.LastSeenAtUtc,
            s.Id == currentSessionId
        )).ToList();
    }

    private static string ParseUserAgent(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent)) return "Standard Browser";

        var os = "Desktop";
        if (userAgent.Contains("Windows NT 10.0", StringComparison.OrdinalIgnoreCase)) os = "Windows";
        else if (userAgent.Contains("Macintosh", StringComparison.OrdinalIgnoreCase) || userAgent.Contains("Mac OS X", StringComparison.OrdinalIgnoreCase)) os = "macOS";
        else if (userAgent.Contains("Android", StringComparison.OrdinalIgnoreCase)) os = "Android";
        else if (userAgent.Contains("iPhone", StringComparison.OrdinalIgnoreCase) || userAgent.Contains("iPad", StringComparison.OrdinalIgnoreCase)) os = "iOS";
        else if (userAgent.Contains("Linux", StringComparison.OrdinalIgnoreCase)) os = "Linux";

        var browser = "Web";
        if (userAgent.Contains("Edg/", StringComparison.OrdinalIgnoreCase)) browser = "Edge";
        else if (userAgent.Contains("Chrome/", StringComparison.OrdinalIgnoreCase)) browser = "Chrome";
        else if (userAgent.Contains("Firefox/", StringComparison.OrdinalIgnoreCase)) browser = "Firefox";
        else if (userAgent.Contains("Safari/", StringComparison.OrdinalIgnoreCase) && !userAgent.Contains("Chrome", StringComparison.OrdinalIgnoreCase)) browser = "Safari";

        return $"{browser} on {os}";
    }
}
