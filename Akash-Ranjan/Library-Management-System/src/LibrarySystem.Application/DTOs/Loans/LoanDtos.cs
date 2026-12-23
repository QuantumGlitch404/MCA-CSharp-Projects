using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Application.DTOs.Loans;

public class LoanDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string BookIsbn { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string MemberCode { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public DateTime LoanDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public LoanStatus Status { get; set; }
    public decimal FineAmount { get; set; }
    public bool IsOverdue { get; set; }
    public int DaysOverdue { get; set; }
    public decimal EstimatedFine { get; set; }
    public int? FineId { get; set; }
    public bool? FineIsPaid { get; set; }
}

public class BorrowBookDto
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public int? LoanPeriodDays { get; set; }
}
