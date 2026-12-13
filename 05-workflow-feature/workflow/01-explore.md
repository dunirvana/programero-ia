# Step 1 - Explore

Goal: understand how an order changes status before touching anything. Nothing is edited in this step.

## Prompt

```text
Read src/OrderApi and tests/OrderApi.Tests. Do not change any file.
Answer in a short list:
1. Which statuses an order can have and which endpoint moves it to each one.
2. Where the status rules live: endpoint, entity or repository.
3. How the tests create orders and control the clock.
4. What could make adding order cancellation risky.
Cite file and member names for every answer.
```

## Findings

- Statuses: `Pending -> Paid -> Shipped` (`OrderStatus`). `POST /orders/{id}/pay` and `POST /orders/{id}/ship` move the order.
- Rules live in the entity: `Order.TryMarkAsPaid` and `Order.TryMarkAsShipped` return `false` on an invalid move, and `OrderEndpoints.ChangeStatus` turns that into `409 Conflict`.
- Time comes from `TimeProvider`. Tests replace it with `FixedTimeProvider` through `OrderApiFactory`, one factory per test class instance.
- Risks: there is no "final" status yet, so nothing stops `pay` or `ship` after a cancellation; the response contract (`OrderResponse`) is used by the tests and would change.
