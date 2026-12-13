# Step 2 - Plan

Goal: agree on the change before any code exists. The plan is reviewed and edited by a person, then approved.

## Prompt

```text
We need order cancellation. Business rules:
- Pending and Paid orders can be cancelled; Shipped orders cannot (customer opens a return).
- A reason is required.
- Cancelling a Paid order records a refund of the full total. Finance runs the refund later.
- Cancelling twice must not record a second refund.
Do not write code yet. Reply with a numbered plan: files to change, tests to add
(name and expected result), and open questions. Keep each step small enough to review in one diff.
```

## Approved plan

1. `OrderStatus`: add `Cancelled`.
2. `Order.Cancel(reason, now)` returns `CancellationOutcome` (`Cancelled`, `AlreadyCancelled`, `NotAllowed`).
   Stores `CancelledAt`, `CancellationReason` and `RefundAmount` (total if Paid, zero if Pending).
3. Unit tests for every outcome, including "second call keeps the first refund and date".
4. `POST /orders/{id}/cancel` with `{ "reason": "..." }`: 200 with the order, 400 without reason,
   404 for unknown id, 409 when shipped. A repeated cancel returns 200 with the order unchanged.
5. `OrderResponse` gains `CancelledAt`, `CancellationReason` and `RefundAmount`.
6. Endpoint tests for each status code.

## Review notes (changed before approving)

- The first version used `DELETE /orders/{id}`. Changed to `POST /orders/{id}/cancel`:
  the order is not deleted, finance still needs it.
- `pay` and `ship` already reject a cancelled order because `TryMarkAsPaid` and `TryMarkAsShipped`
  only accept `Pending` and `Paid`. Added a test for `pay` after cancel instead of new code.
- Out of scope: calling the payment gateway and concurrency control (the real system uses a row version).
