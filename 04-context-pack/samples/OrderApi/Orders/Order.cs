namespace OrderApi.Orders;

public enum CustomerTier { Regular, Gold, Wholesale }

public sealed record OrderItem(string Sku, int Quantity, decimal UnitPrice)
{
    public decimal Subtotal => Quantity * UnitPrice;
}

public sealed record Order(Guid Id, CustomerTier Tier, IReadOnlyList<OrderItem> Items, string? Coupon)
{
    public decimal Subtotal => Items.Sum(item => item.Subtotal);
}
