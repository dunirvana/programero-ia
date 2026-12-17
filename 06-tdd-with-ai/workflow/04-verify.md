# Step 4 - Verify: tests the implementation has never seen

Examples can be satisfied by memorizing them. This version passes every test of the red step:

```csharp
var fine = amount == 117.25m ? 2.35m : 20m;
var interest = daysLate switch { 1 => 0.33m, 3 => 1.00m, 15 => 5.00m, _ => 10.00m };
```

It fails both tests in `LateFeeInvariantTests`, which were written after the green step.

## Prompt (new session)

```text
Read workflow/01-test-list.md and tests/Billing.Tests. Do not read src/.
Propose up to three invariants: properties that hold for any valid amount and date,
not new examples. For each one, describe a wrong implementation that passes the
current tests and would fail the invariant. Do not write code yet.
```

## Checklist

- `git status --short tests/` was empty at the end of the green step.
- No literal from the tests appears in the production code.
- Each rule in the list has a test, and each "ASK" answer has one too.
- Breaking a rule on purpose (remove the rounding mode, ignore holidays) makes a test fail.
