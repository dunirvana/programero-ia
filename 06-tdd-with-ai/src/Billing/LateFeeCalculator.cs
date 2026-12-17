namespace Billing;

public sealed class LateFeeCalculator(IReadOnlySet<DateOnly> holidays)
{
    private const decimal FineRate = 0.02m;
    private const decimal MonthlyInterestRate = 0.01m;
    private const int DaysPerMonth = 30;

    public LateFeeResult Calculate(decimal amount, DateOnly dueDate, DateOnly paymentDate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        if (paymentDate <= NextBusinessDay(dueDate))
            return new LateFeeResult(amount, 0m, 0m);

        var daysLate = paymentDate.DayNumber - dueDate.DayNumber;
        var fine = RoundToCents(amount * FineRate);
        var interest = RoundToCents(amount * MonthlyInterestRate * daysLate / DaysPerMonth);

        return new LateFeeResult(amount, fine, interest);
    }

    private DateOnly NextBusinessDay(DateOnly date)
    {
        while (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || holidays.Contains(date))
            date = date.AddDays(1);

        return date;
    }

    private static decimal RoundToCents(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
