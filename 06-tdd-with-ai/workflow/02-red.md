# Step 2 - Red: tests that fail for the right reason

## Prompt

```text
Write the tests for the reviewed list in workflow/01-test-list.md, in
tests/Billing.Tests/LateFeeCalculatorTests.cs. Use literal expected values from the list;
never compute the expected value in the test.
Create only the signatures needed to compile, throwing NotImplementedException.
Do not implement any rule.
Run: dotnet test --project tests/Billing.Tests
Show the output and, for each failure, say why it failed. Stop. Do not commit.
```

## Before committing the red step

- Every test fails, and the reason is `NotImplementedException`, not a typo or a build error.
- A test that already passes is suspicious: it may not be testing anything.
- The expected values match the reviewed list. Check them by hand, this is the contract.

Commit the tests. From here on, they are the reference for the next step.
