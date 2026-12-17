# Step 1 - Test list, before any code

The list is written in business language and reviewed by a person. No test and no code yet.

## Prompt

```text
We need to calculate late fees for an overdue invoice. Business rules:
- Paid up to the due date: no charges.
- Due date on a weekend or holiday: it can be paid on the next business day without charges.
- Late: a single 2% fine plus simple interest of 1% per month, charged per day (month = 30 days).
- Fine and interest are rounded to cents separately because the invoice shows both lines.

Do not write code or tests. List the test scenarios, each with concrete input and expected output.
Mark with "ASK" every scenario whose expected output the rules above do not define.
```

## Reviewed list

1. Paid one day early and on the due date: no charges.
2. 1000.00 paid 1, 15 and 30 days late: fine 20.00, interest 0.33, 5.00 and 10.00.
3. Due on Saturday, paid on Monday: no charges.
4. Due on a Friday holiday, paid on Monday: no charges.
5. ASK: due on Saturday, paid on Tuesday: 1 or 3 days of interest?
   Answer: 3. The extension only applies to who pays on the next business day.
6. ASK: 2% of 117.25 is 2.345. Is the fine 2.34 or 2.35?
   Answer: 2.35. Half a cent is rounded up.
7. ASK: zero or negative amount?
   Answer: reject it, it is a bug in the caller.
