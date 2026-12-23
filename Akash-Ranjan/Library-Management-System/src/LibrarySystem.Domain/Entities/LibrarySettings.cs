using LibrarySystem.Domain.Common;

namespace LibrarySystem.Domain.Entities;

public class LibrarySettings : BaseEntity
{
    public int LoanPeriodDays { get; set; } = 14;
    public decimal FinePerDay { get; set; } = 5.00m;
    public int ReservationExpiryDays { get; set; } = 3;
}
