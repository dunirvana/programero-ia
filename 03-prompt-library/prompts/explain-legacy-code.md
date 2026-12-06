---
name: explain-legacy-code
description: Explain legacy code to the person who has to change it, separating facts from guesses.
variables: goal, code
---

## Before

What does this code do?

## Prompt

You are helping a developer who just joined the team and has to change the legacy code below. Nobody who wrote it is still around and there are no tests.

<goal>
{{goal}}
</goal>

<code>
{{code}}
</code>

Explain the code so they can make the change safely. Answer in four parts:

1. Summary: what the code does, in at most three sentences.
2. Business rules: each rule hidden in the code, citing the condition where it lives.
3. Facts and guesses: mark each statement as "from the code" or "guess". Magic numbers and names that do not explain themselves are guesses until someone confirms them.
4. Before changing: what to cover with tests first, and the questions to ask the business team.

Do not suggest a rewrite. The goal is to change this code, not to replace it.

## Example input

goal: Add free shipping for orders above BRL 300 delivered to the South region (PR, SC, RS).

code: samples/LegacyFreightCalculator.cs

```csharp
public class FreightCalculator
{
    public decimal Calc(Order o)
    {
        decimal f = 0;
        if (o.State == "SP" || o.State == "RJ" || o.State == "MG")
            f = 15;
        else
            f = 25;
        if (o.Weight > 30)
            f = f + (o.Weight - 30) * 1.2m;
        if (o.Total > 500 && o.Customer.Type == 2)
            f = 0;
        if (DateTime.Today.Month == 11)
            f = f * 0.5m;
        return Math.Round(f, 2);
    }
}
```

## Example output

1. Summary: calculates the shipping fee of an order. It starts from a base fee by state, adds a fee per extra weight, zeroes the fee for one customer type on large orders and halves it in November.

2. Business rules:
- SP, RJ and MG pay 15; every other state pays 25 (`o.State == ...`).
- Each unit of weight above 30 adds 1.2 (`o.Weight > 30`).
- Orders above 500 from customers of type 2 ship free (`o.Total > 500 && o.Customer.Type == 2`).
- Every November the fee is cut in half (`DateTime.Today.Month == 11`).

3. Facts and guesses:
- From the code: the November discount is applied after the free shipping rule, so it never turns a free order into a paid one.
- From the code: the result depends on the current date, so the same order has a different fee in November.
- Guess: weight is in kilograms.
- Guess: customer type 2 is a wholesale or partner customer.
- Guess: the November rule was a Black Friday campaign that nobody removed.

4. Before changing:
- Write characterization tests for each branch with the current values, including one order in November. Inject the date (a `TimeProvider`, for example) so the tests do not depend on the month they run.
- Questions for the business team: does "above 300" use the order total before or after discounts? Is the November discount still valid? What is customer type 2? Is the new South rule applied before or after the weight fee?
