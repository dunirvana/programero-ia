namespace OrderApi.Orders;

public sealed record CreateOrderRequest(string CustomerEmail, decimal Total);

public sealed record OrderResponse(
    Guid Id,
    string CustomerEmail,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt)
{
    public static OrderResponse From(Order order) => new(
        order.Id,
        order.CustomerEmail,
        order.Total,
        order.Status.ToString(),
        order.CreatedAt);
}
