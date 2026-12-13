using OrderApi.Orders;
using Xunit;

namespace OrderApi.Tests;

public sealed class OrderCancellationTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset CancelledAt = CreatedAt.AddHours(2);

    [Fact]
    public void Pending_order_is_cancelled_without_refund()
    {
        var order = Order.Create("ana@example.com", 300m, CreatedAt);

        var outcome = order.Cancel("Customer changed their mind", CancelledAt);

        Assert.Equal(CancellationOutcome.Cancelled, outcome);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(0m, order.RefundAmount);
        Assert.Equal(CancelledAt, order.CancelledAt);
    }

    [Fact]
    public void Paid_order_records_refund_of_the_full_total()
    {
        var order = Order.Create("ana@example.com", 300m, CreatedAt);
        order.TryMarkAsPaid();

        var outcome = order.Cancel("Out of stock", CancelledAt);

        Assert.Equal(CancellationOutcome.Cancelled, outcome);
        Assert.Equal(300m, order.RefundAmount);
    }

    [Fact]
    public void Shipped_order_is_not_cancelled()
    {
        var order = Order.Create("ana@example.com", 300m, CreatedAt);
        order.TryMarkAsPaid();
        order.TryMarkAsShipped();

        var outcome = order.Cancel("Too late", CancelledAt);

        Assert.Equal(CancellationOutcome.NotAllowed, outcome);
        Assert.Equal(OrderStatus.Shipped, order.Status);
        Assert.Null(order.CancelledAt);
        Assert.Equal(0m, order.RefundAmount);
    }

    [Fact]
    public void Second_cancellation_keeps_the_first_refund_and_date()
    {
        var order = Order.Create("ana@example.com", 300m, CreatedAt);
        order.TryMarkAsPaid();
        order.Cancel("Out of stock", CancelledAt);

        var outcome = order.Cancel("Clicked twice", CancelledAt.AddMinutes(5));

        Assert.Equal(CancellationOutcome.AlreadyCancelled, outcome);
        Assert.Equal(300m, order.RefundAmount);
        Assert.Equal(CancelledAt, order.CancelledAt);
        Assert.Equal("Out of stock", order.CancellationReason);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Blank_reason_is_rejected(string reason)
    {
        var order = Order.Create("ana@example.com", 300m, CreatedAt);

        Assert.Throws<ArgumentException>(() => order.Cancel(reason, CancelledAt));
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void Cancelled_order_cannot_be_paid_or_shipped()
    {
        var order = Order.Create("ana@example.com", 300m, CreatedAt);
        order.Cancel("Duplicate order", CancelledAt);

        Assert.False(order.TryMarkAsPaid());
        Assert.False(order.TryMarkAsShipped());
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }
}
