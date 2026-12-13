namespace OrderApi.Orders;

public sealed class Order
{
    private Order(Guid id, string customerEmail, decimal total, DateTimeOffset createdAt)
    {
        Id = id;
        CustomerEmail = customerEmail;
        Total = total;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }
    public string CustomerEmail { get; }
    public decimal Total { get; }
    public DateTimeOffset CreatedAt { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public DateTimeOffset? CancelledAt { get; private set; }
    public string? CancellationReason { get; private set; }
    public decimal RefundAmount { get; private set; }

    public static Order Create(string customerEmail, decimal total, DateTimeOffset now) =>
        new(Guid.NewGuid(), customerEmail.Trim(), total, now);

    public bool TryMarkAsPaid()
    {
        if (Status != OrderStatus.Pending)
            return false;

        Status = OrderStatus.Paid;
        return true;
    }

    public bool TryMarkAsShipped()
    {
        if (Status != OrderStatus.Paid)
            return false;

        Status = OrderStatus.Shipped;
        return true;
    }

    public CancellationOutcome Cancel(string reason, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        if (Status == OrderStatus.Cancelled)
            return CancellationOutcome.AlreadyCancelled;
        if (Status == OrderStatus.Shipped)
            return CancellationOutcome.NotAllowed;

        RefundAmount = Status == OrderStatus.Paid ? Total : 0m;
        Status = OrderStatus.Cancelled;
        CancelledAt = now;
        CancellationReason = reason.Trim();
        return CancellationOutcome.Cancelled;
    }
}
