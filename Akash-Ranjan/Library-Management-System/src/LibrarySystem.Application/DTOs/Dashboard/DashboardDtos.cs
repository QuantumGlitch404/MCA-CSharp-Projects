using LibrarySystem.Application.DTOs.Loans;

namespace LibrarySystem.Application.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalBooks { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int TotalMembers { get; set; }
    public int ActiveLoans { get; set; }
    public int OverdueLoans { get; set; }
    public decimal TotalUnpaidFines { get; set; }
    public int UnpaidFineCount { get; set; }
    public decimal CurrentFinePerDay { get; set; }
    public int CurrentLoanPeriodDays { get; set; }
    public IReadOnlyList<LoanDto> RecentOverdueLoans { get; set; } = Array.Empty<LoanDto>();
}
