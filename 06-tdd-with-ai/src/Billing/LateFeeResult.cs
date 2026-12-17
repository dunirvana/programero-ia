namespace Billing;

public sealed record LateFeeResult(decimal Amount, decimal Fine, decimal Interest)
{
    public decimal Total => Amount + Fine + Interest;
}
