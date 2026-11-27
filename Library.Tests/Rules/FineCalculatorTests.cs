using Library.Rules;

namespace Library.Tests.Rules;

public class FineCalculatorTests
{
    [Fact]
    public void CalculateFine_OnTime_ReturnsZero()
    {
        var due = new DateTime(2026, 1, 15);
        var returned = new DateTime(2026, 1, 15);

        Assert.Equal(0m, FineCalculator.CalculateFine(due, returned));
    }

    [Fact]
    public void CalculateFine_Early_ReturnsZero()
    {
        var due = new DateTime(2026, 1, 15);
        var returned = new DateTime(2026, 1, 10);

        Assert.Equal(0m, FineCalculator.CalculateFine(due, returned));
    }

    [Fact]
    public void CalculateFine_TenDaysLate_ReturnsFiveDollars()
    {
        var due = new DateTime(2026, 1, 1);
        var returned = new DateTime(2026, 1, 11);

        // 10 days × $0.50 = $5.00
        Assert.Equal(5.00m, FineCalculator.CalculateFine(due, returned));
    }

    [Fact]
    public void CalculateFine_VeryLate_IsCappedAtTwenty()
    {
        var due = new DateTime(2026, 1, 1);
        var returned = new DateTime(2026, 3, 1); // well over 40 late days

        Assert.Equal(20.00m, FineCalculator.CalculateFine(due, returned));
    }

    [Fact]
    public void CalculateFine_ExactlyFortyDays_HitsCap()
    {
        var due = new DateTime(2026, 1, 1);
        var returned = due.AddDays(40); // 40 × 0.50 = 20.00

        Assert.Equal(20.00m, FineCalculator.CalculateFine(due, returned));
    }
}
