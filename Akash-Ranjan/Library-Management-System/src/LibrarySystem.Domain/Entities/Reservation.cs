using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Domain.Entities;

public class Reservation : BaseEntity
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime ReservationDate { get; set; } = DateTime.UtcNow;
    public DateTime ExpiryDate { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    public Book Book { get; set; } = null!;
    public Member Member { get; set; } = null!;
}
