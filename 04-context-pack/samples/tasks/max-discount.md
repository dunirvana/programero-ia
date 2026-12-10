Finance asked for a cap: the total discount of an order can never be more than 30% of the subtotal,
whatever the combination of customer tier, coupon and quantity.

- Keep the current rules; only the sum is capped.
- The response of GET /orders/{id}/total must show the capped percent.
- Add tests for Wholesale + BLACKFRIDAY + 50 items (15 + 20 + 5 = 40%, capped at 30%).
