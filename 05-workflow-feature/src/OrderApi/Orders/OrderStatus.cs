namespace OrderApi.Orders;

public enum OrderStatus
{
    Pending,
    Paid,
    Shipped,
    Cancelled,
}

public enum CancellationOutcome
{
    Cancelled,
    AlreadyCancelled,
    NotAllowed,
}
