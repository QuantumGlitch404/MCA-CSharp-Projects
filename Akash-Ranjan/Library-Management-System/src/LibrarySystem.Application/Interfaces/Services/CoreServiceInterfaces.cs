using LibrarySystem.Application.DTOs.Auth;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Services;

public interface IJwtTokenService
{
    AuthResponseDto GenerateToken(string userId, string email, string fullName, int? memberId, IReadOnlyList<string> roles);
}

public interface IFineCalculator
{
    int CalculateOverdueDays(DateTime dueDate, DateTime asOfDate);
    decimal CalculateFine(DateTime dueDate, DateTime returnDate, decimal finePerDay);
}

public interface ISettingsService
{
    Task<LibrarySettings> GetCurrentSettingsAsync(CancellationToken ct = default);
}
