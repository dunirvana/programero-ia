namespace OrderApi.Orders;

public sealed class DiscountPolicy
{
    // Percent off the subtotal. Tier and coupon discounts add up.
    public decimal PercentFor(Order order)
    {
        var percent = order.Tier switch
        {
            CustomerTier.Gold => 10m,
            CustomerTier.Wholesale => 15m,
            _ => 0m,
        };

        if (order.Coupon is "BLACKFRIDAY")
            percent += 20m;
        else if (order.Coupon is "WELCOME")
            percent += 5m;

        if (order.Items.Sum(item => item.Quantity) >= 50)
            percent += 5m;

        return percent;
    }
}
