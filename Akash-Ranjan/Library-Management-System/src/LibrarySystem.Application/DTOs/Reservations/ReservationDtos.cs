using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Application.DTOs.Reservations;

public class ReservationDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public ReservationStatus Status { get; set; }
}

public class CreateReservationDto
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
}
