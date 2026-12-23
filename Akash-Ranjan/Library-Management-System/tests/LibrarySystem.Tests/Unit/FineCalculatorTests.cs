using FluentAssertions;
using LibrarySystem.Application.Services;
using Xunit;

namespace LibrarySystem.Tests.Unit;

public class FineCalculatorTests
{
    private readonly FineCalculator _calculator = new();

    [Fact]
    public void CalculateFine_ReturnedBeforeDueDate_ReturnsZero()
    {
        var due = new DateTime(2026, 5, 15, 0, 0, 0, DateTimeKind.Utc);
        var returned = due.AddDays(-2);

        _calculator.CalculateFine(due, returned, 5.00m).Should().Be(0m);
        _calculator.CalculateOverdueDays(due, returned).Should().Be(0);
    }

    [Fact]
    public void CalculateFine_ReturnedOnExactDueDate_ReturnsZero()
    {
        var due = new DateTime(2026, 5, 15, 10, 0, 0, DateTimeKind.Utc);
        var returned = new DateTime(2026, 5, 15, 22, 0, 0, DateTimeKind.Utc);

        _calculator.CalculateFine(due, returned, 5.00m).Should().Be(0m);
        _calculator.CalculateOverdueDays(due, returned).Should().Be(0);
    }

    [Fact]
    public void CalculateFine_ReturnedOneDayLate_ChargesOneDay()
    {
        var due = new DateTime(2026, 5, 15, 0, 0, 0, DateTimeKind.Utc);
        var returned = due.AddDays(1);

        _calculator.CalculateOverdueDays(due, returned).Should().Be(1);
        _calculator.CalculateFine(due, returned, 5.00m).Should().Be(5.00m);
    }

    [Theory]
    [InlineData(3, 5.00, 15.00)]
    [InlineData(7, 2.50, 17.50)]
    [InlineData(10, 0.00, 0.00)]
    public void CalculateFine_MultipleDaysLate_CalculatesExpectedAmount(int daysLate, decimal rate, decimal expected)
    {
        var due = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc);
        var returned = due.AddDays(daysLate);

        _calculator.CalculateFine(due, returned, rate).Should().Be(expected);
    }

    [Fact]
    public void CalculateFine_NegativeRate_ThrowsArgumentOutOfRangeException()
    {
        var due = DateTime.UtcNow;
        var act = () => _calculator.CalculateFine(due, due.AddDays(1), -1m);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
