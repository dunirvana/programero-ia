namespace OrderApi.Orders;

public sealed record CreateOrderRequest(string CustomerEmail, decimal Total);

public sealed record CancelOrderRequest(string? Reason);

public sealed record OrderResponse(
    Guid Id,
    string CustomerEmail,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CancelledAt,
    string? CancellationReason,
    decimal RefundAmount)
{
    public static OrderResponse From(Order order) => new(
        order.Id,
        order.CustomerEmail,
        order.Total,
        order.Status.ToString(),
        order.CreatedAt,
        order.CancelledAt,
        order.CancellationReason,
        order.RefundAmount);
}
