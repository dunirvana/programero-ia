using Xunit;

namespace Billing.Tests;

public class LateFeeCalculatorTests
{
    private static readonly DateOnly Thursday = new(2026, 12, 10);
    private static readonly DateOnly Saturday = new(2026, 12, 12);
    private static readonly DateOnly Christmas = new(2026, 12, 25);

    private readonly LateFeeCalculator calculator = new(new HashSet<DateOnly> { Christmas });

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Payment_up_to_the_due_date_has_no_charges(int daysFromDueDate)
    {
        var result = calculator.Calculate(1000m, Thursday, Thursday.AddDays(daysFromDueDate));

        Assert.Equal(new LateFeeResult(1000m, 0m, 0m), result);
    }

    public static TheoryData<int, decimal> LatePayments => new()
    {
        { 1, 0.33m },
        { 15, 5.00m },
        { 30, 10.00m },
    };

    [Theory]
    [MemberData(nameof(LatePayments))]
    public void Late_payment_has_a_single_fine_and_daily_interest(int daysLate, decimal interest)
    {
        var result = calculator.Calculate(1000m, Thursday, Thursday.AddDays(daysLate));

        Assert.Equal(20m, result.Fine);
        Assert.Equal(interest, result.Interest);
        Assert.Equal(1020m + interest, result.Total);
    }

    [Fact]
    public void Due_date_on_a_weekend_can_be_paid_on_monday_without_charges()
    {
        var result = calculator.Calculate(1000m, Saturday, Saturday.AddDays(2));

        Assert.Equal(1000m, result.Total);
    }

    [Fact]
    public void Due_date_on_a_holiday_can_be_paid_on_the_next_business_day_without_charges()
    {
        var mondayAfterChristmas = new DateOnly(2026, 12, 28);

        var result = calculator.Calculate(1000m, Christmas, mondayAfterChristmas);

        Assert.Equal(1000m, result.Total);
    }

    [Fact]
    public void After_the_extended_date_interest_counts_from_the_original_due_date()
    {
        var tuesday = Saturday.AddDays(3);

        var result = calculator.Calculate(1000m, Saturday, tuesday);

        Assert.Equal(20m, result.Fine);
        Assert.Equal(1.00m, result.Interest);
    }

    [Fact]
    public void Half_cent_is_rounded_up()
    {
        // 2% of 117.25 is 2.345
        var result = calculator.Calculate(117.25m, Thursday, Thursday.AddDays(1));

        Assert.Equal(2.35m, result.Fine);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Amount_must_be_positive(int amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => calculator.Calculate(amount, Thursday, Thursday));
    }
}
