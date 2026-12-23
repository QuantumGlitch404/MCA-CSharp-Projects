namespace LibrarySystem.Application.DTOs.Fines;

public class FineDto
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberCode { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidDate { get; set; }
}
