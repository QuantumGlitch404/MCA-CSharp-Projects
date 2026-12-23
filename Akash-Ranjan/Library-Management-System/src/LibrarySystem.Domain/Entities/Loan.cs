using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Domain.Entities;

public class Loan : BaseEntity
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime LoanDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;
    public decimal FineAmount { get; set; }

    public Book Book { get; set; } = null!;
    public Member Member { get; set; } = null!;
    public Fine? Fine { get; set; }

    public bool IsOverdue(DateTime asOfUtc) =>
        ReturnDate is null && DueDate < asOfUtc;
}
