public class InstallmentCalculator
{
    public IReadOnlyList<decimal> Split(decimal total, int installments)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(installments);

        var baseValue = Math.Round(total / installments, 2, MidpointRounding.ToZero);
        var remainder = total - baseValue * installments;

        var result = Enumerable.Repeat(baseValue, installments).ToList();
        result[0] += remainder;
        return result;
    }
}
