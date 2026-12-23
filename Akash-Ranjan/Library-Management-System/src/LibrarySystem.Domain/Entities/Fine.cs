using LibrarySystem.Domain.Common;

namespace LibrarySystem.Domain.Entities;

public class Fine : BaseEntity
{
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidDate { get; set; }

    public Loan Loan { get; set; } = null!;
}
