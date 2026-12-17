using Xunit;

namespace Billing.Tests;

public class LateFeeInvariantTests
{
    private static readonly DateOnly DueDate = new(2026, 12, 10);

    private readonly LateFeeCalculator calculator = new(new HashSet<DateOnly>());

    [Fact]
    public void One_month_late_always_costs_three_percent()
    {
        for (var amount = 1m; amount <= 2000m; amount++)
        {
            var result = calculator.Calculate(amount, DueDate, DueDate.AddDays(30));

            Assert.Equal(amount * 1.03m, result.Total);
        }
    }

    [Fact]
    public void Total_never_decreases_and_the_fine_never_changes_as_days_pass()
    {
        var previous = calculator.Calculate(117.25m, DueDate, DueDate.AddDays(1));

        for (var daysLate = 2; daysLate <= 365; daysLate++)
        {
            var current = calculator.Calculate(117.25m, DueDate, DueDate.AddDays(daysLate));

            Assert.True(current.Total >= previous.Total, $"Total decreased on day {daysLate}");
            Assert.Equal(previous.Fine, current.Fine);
            previous = current;
        }
    }
}
