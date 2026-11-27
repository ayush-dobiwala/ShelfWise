using Library.Rules;

namespace Library.Tests.Rules;

public class DueDateCalculatorTests
{
    [Fact]
    public void CalculateDueDate_AddsFourteenDays()
    {
        var checkout = new DateTime(2026, 1, 1);

        var due = DueDateCalculator.CalculateDueDate(checkout);

        Assert.Equal(new DateTime(2026, 1, 15), due);
    }

    [Fact]
    public void CalculateDueDate_IgnoresTimeOfDay()
    {
        var checkout = new DateTime(2026, 3, 10, 22, 45, 0);

        var due = DueDateCalculator.CalculateDueDate(checkout);

        Assert.Equal(new DateTime(2026, 3, 24), due);
        Assert.Equal(TimeSpan.Zero, due.TimeOfDay);
    }

    [Fact]
    public void LoanPeriodDays_IsFourteen()
    {
        Assert.Equal(14, DueDateCalculator.LoanPeriodDays);
    }
}
