# Step 4 - Verify

Goal: check the result against the plan, not against "the tests are green".

## Checklist

- [ ] `docker compose run --rm tests` passes, and the output was read, not just the last line.
- [ ] Every rule in `02-plan.md` has a test with the expected status code or value.
- [ ] The diff only touches files named in the prompts.
- [ ] No existing test was changed to make the new code pass.
- [ ] The endpoint was called by hand once (see README) and the JSON makes sense.

## Review prompt (fresh session, no history of the implementation)

```text
Review the changes in the last two commits of 05-workflow-feature against
workflow/02-plan.md. For each business rule, point to the code and to the test that covers it.
Report only gaps that affect correctness: missing rules, missing tests, wrong status codes.
Skip style.
```

## Result

- Gap: the "cancelling twice" rule had a unit test in `OrderCancellationTests`, but no endpoint test.
  The behavior was right (`AlreadyCancelled` falls through to `200 OK`), yet a later change to the
  endpoint could break it silently. Added `Repeated_cancel_returns_200_without_a_second_refund`.
- No code change was needed.
