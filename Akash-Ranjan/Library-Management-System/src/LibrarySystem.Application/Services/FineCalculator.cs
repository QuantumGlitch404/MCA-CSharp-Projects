using LibrarySystem.Application.Interfaces.Services;

namespace LibrarySystem.Application.Services;

public sealed class FineCalculator : IFineCalculator
{
    public int CalculateOverdueDays(DateTime dueDate, DateTime asOfDate)
    {
        var days = (asOfDate.Date - dueDate.Date).Days;
        return days > 0 ? days : 0;
    }

    public decimal CalculateFine(DateTime dueDate, DateTime returnDate, decimal finePerDay)
    {
        if (finePerDay < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(finePerDay), "Fine per day cannot be negative.");
        }

        var overdueDays = CalculateOverdueDays(dueDate, returnDate);
        return Math.Round(overdueDays * finePerDay, 2, MidpointRounding.AwayFromZero);
    }
}
