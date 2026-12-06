---
name: xunit-tests
description: Write xUnit tests for an existing C# class from its business rules.
variables: rules, code
---

## Before

Write unit tests for this class.

## Prompt

You are writing automated tests for a .NET project that uses xUnit. The tests document the business rules below, so someone reading only the test names must understand each rule.

<business_rules>
{{rules}}
</business_rules>

<code>
{{code}}
</code>

Write xUnit tests for the class above.

- One behavior per test, named Method_Scenario_ExpectedResult.
- Use [Theory] with [InlineData] when only the data changes.
- Cover every business rule and the edge cases: zero, negative values, rounding and the largest allowed value.
- If the code breaks a business rule, still write the test that expresses the rule. Never change a test to match a bug: list it under "Expected failures".

Output: a single C# file starting with `using Xunit;`, followed by the "Expected failures" list (or "Expected failures: none").

## Example input

rules: samples/installment-rules.md

code: samples/InstallmentCalculatorFixed.cs

```csharp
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
```

## Example output

```csharp
using Xunit;

public class InstallmentCalculatorTests
{
    private readonly InstallmentCalculator _calculator = new();

    [Theory]
    [InlineData(10000, 3)]
    [InlineData(9999, 7)]
    [InlineData(150000, 12)]
    public void Split_ValidInput_SumEqualsTotal(int totalInCents, int installments)
    {
        var total = totalInCents / 100m;

        var result = _calculator.Split(total, installments);

        Assert.Equal(total, result.Sum());
    }

    [Fact]
    public void Split_NonExactDivision_RemainderGoesToFirstInstallment()
    {
        var result = _calculator.Split(100m, 3);

        Assert.Equal(new[] { 33.34m, 33.33m, 33.33m }, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Split_ZeroOrNegativeInstallments_Throws(int installments)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Split(100m, installments));
    }

    [Fact]
    public void Split_MoreThanTwelveInstallments_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Split(100m, 13));
    }
}
```

Expected failures:
- Split_MoreThanTwelveInstallments_Throws: rule 3 limits orders to 12 installments, but Split accepts any positive number.
