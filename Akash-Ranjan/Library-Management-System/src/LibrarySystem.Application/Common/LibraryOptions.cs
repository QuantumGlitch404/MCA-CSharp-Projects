namespace LibrarySystem.Application.Common;

public class LibraryOptions
{
    public const string SectionName = "LibrarySettings";

    public int LoanPeriodDays { get; set; } = 14;
    public decimal FinePerDay { get; set; } = 5.00m;
    public int ReservationExpiryDays { get; set; } = 3;
}
