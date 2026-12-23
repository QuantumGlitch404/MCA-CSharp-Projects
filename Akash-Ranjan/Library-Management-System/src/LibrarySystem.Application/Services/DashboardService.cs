using LibrarySystem.Application.DTOs.Dashboard;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;

namespace LibrarySystem.Application.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _uow;
    private readonly IFineCalculator _fineCalculator;
    private readonly ISettingsService _settingsService;

    public DashboardService(IUnitOfWork uow, IFineCalculator fineCalculator, ISettingsService settingsService)
    {
        _uow = uow;
        _fineCalculator = fineCalculator;
        _settingsService = settingsService;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var settings = await _settingsService.GetCurrentSettingsAsync(ct);

        var books = await _uow.Books.GetAllAsync(ct);
        var totalMembers = await _uow.Members.CountAsync(ct: ct);
        var activeLoans = await _uow.Loans.GetActiveLoanCountAsync(now, ct);
        var overdueLoans = await _uow.Loans.GetOverdueLoansAsync(now, ct);
        var unpaidFines = await _uow.Fines.GetAllWithDetailsAsync(isPaid: false, ct);

        // Compute decimal sum in memory to remain 100% compatible with SQLite.
        var totalUnpaidFines = unpaidFines.Sum(f => f.Amount);

        return new DashboardSummaryDto
        {
            TotalBooks = books.Count,
            TotalCopies = books.Sum(b => b.TotalCopies),
            AvailableCopies = books.Sum(b => b.AvailableCopies),
            TotalMembers = totalMembers,
            ActiveLoans = activeLoans,
            OverdueLoans = overdueLoans.Count,
            TotalUnpaidFines = totalUnpaidFines,
            UnpaidFineCount = unpaidFines.Count,
            CurrentFinePerDay = settings.FinePerDay,
            CurrentLoanPeriodDays = settings.LoanPeriodDays,
            RecentOverdueLoans = overdueLoans
                .OrderBy(l => l.DueDate)
                .Take(5)
                .Select(l => LoanService.MapToDto(l, l.Book, l.Member, _fineCalculator, settings.FinePerDay, now))
                .ToList()
        };
    }
}
