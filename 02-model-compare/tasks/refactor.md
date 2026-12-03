Refactor the method below. Keep the public signature and behavior, remove duplication, make the discount rules easy to extend and list any behavior you were not sure how to preserve.

```csharp
public decimal CalculateTotal(Order order)
{
    decimal total = 0;
    foreach (var item in order.Items)
    {
        if (item.Category == "parts")
            total += item.Price * item.Quantity * (order.Customer.IsDealer ? 0.85m : 1m);
        else if (item.Category == "service")
            total += item.Price * item.Quantity * (order.Customer.IsDealer ? 0.90m : 1m);
        else
            total += item.Price * item.Quantity;
    }
    if (order.Coupon != null && order.Coupon.ExpiresAt > DateTime.Now)
        total -= total * order.Coupon.Percent / 100;
    return Math.Round(total, 2);
}
```
