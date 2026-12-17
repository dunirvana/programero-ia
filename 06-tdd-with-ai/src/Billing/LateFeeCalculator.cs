namespace Billing;

public sealed class LateFeeCalculator(IReadOnlySet<DateOnly> holidays)
{
    public LateFeeResult Calculate(decimal amount, DateOnly dueDate, DateOnly paymentDate) =>
        throw new NotImplementedException();
}
