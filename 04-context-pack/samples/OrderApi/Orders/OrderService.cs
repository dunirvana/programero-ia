namespace OrderApi.Orders;

public sealed class OrderService(IOrderRepository repository, DiscountPolicy discountPolicy)
{
    public async Task<OrderTotal> CalculateTotalAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await repository.GetAsync(orderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order {orderId} not found");

        var percent = discountPolicy.PercentFor(order);
        var discount = Math.Round(order.Subtotal * percent / 100m, 2, MidpointRounding.AwayFromZero);

        return new OrderTotal(order.Id, order.Subtotal, percent, discount, order.Subtotal - discount);
    }
}

public sealed record OrderTotal(Guid OrderId, decimal Subtotal, decimal DiscountPercent, decimal Discount, decimal Total);
