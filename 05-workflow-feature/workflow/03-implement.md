# Step 3 - Implement, one plan item at a time

Each prompt covers a slice of the approved plan (`02-plan.md`), ends with the test run and stops.
A person reads the diff and commits before the next prompt.

## Prompt A - domain rule (plan items 1 to 3)

```text
Implement items 1, 2 and 3 of workflow/02-plan.md. Touch only src/OrderApi/Orders/Order.cs,
src/OrderApi/Orders/OrderStatus.cs and a new tests/OrderApi.Tests/OrderCancellationTests.cs.
Follow the style of TryMarkAsPaid. Do not change existing tests.
Run: dotnet test --project tests/OrderApi.Tests
Show the command output and stop. Do not commit.
```

## Prompt B - endpoint (plan items 4 to 6)

```text
Implement items 4, 5 and 6 of workflow/02-plan.md. Map the endpoint in OrderEndpoints
next to pay and ship, using typed results like the existing handlers.
Add the endpoint tests to OrderEndpointsTests and keep one OrderApiFactory per test.
Do not change Order.Cancel; if the endpoint needs something else from it, stop and ask.
Run: dotnet test --project tests/OrderApi.Tests
Show the command output and stop. Do not commit.
```

## When to take the keyboard

- The diff touches a file that is not in the prompt: stop, revert that file, restate the limit.
- The same test fails after two fixes: stop and debug it yourself, or start a new session
  with what you learned. A third round of "still failing, try again" rarely helps.
- The change is a one-line rename: do it by hand, it is faster than reviewing a prompt.
