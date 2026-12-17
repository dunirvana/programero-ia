# Step 3 - Green: the tests are read-only

## Prompt

```text
Make the tests in tests/Billing.Tests pass by implementing LateFeeCalculator.
The tests are the contract: do not edit, delete, skip or add tests.
Implement the rules in workflow/01-test-list.md for any valid input, not only the
values used in the tests. Do not hard-code expected values.
If a test looks wrong or contradicts the rules, stop and tell me which one and why.
Run: dotnet test --project tests/Billing.Tests
Show the command output and stop. Do not commit.
```

## Check that the contract did not change

```bash
git status --short tests/
```

No output means no test was edited, deleted or created since the red commit.
Any line here is a reason to stop and read that diff before looking at the production code.
