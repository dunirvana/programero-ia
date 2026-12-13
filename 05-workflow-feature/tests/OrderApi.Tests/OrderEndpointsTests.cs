using System.Net;
using System.Net.Http.Json;
using OrderApi.Orders;
using Xunit;

namespace OrderApi.Tests;

public sealed class OrderEndpointsTests : IAsyncDisposable
{
    private readonly OrderApiFactory factory = new();
    private readonly HttpClient client;

    public OrderEndpointsTests() => client = factory.CreateClient();

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => factory.DisposeAsync();

    [Fact]
    public async Task Create_returns_pending_order_that_can_be_read_back()
    {
        var created = await CreateOrderAsync(250m);

        var order = await client.GetFromJsonAsync<OrderResponse>($"/orders/{created.Id}", Token);

        Assert.NotNull(order);
        Assert.Equal("Pending", order.Status);
        Assert.Equal(250m, order.Total);
        Assert.Equal(factory.Clock.Now, order.CreatedAt);
    }

    [Fact]
    public async Task Create_rejects_missing_email_and_non_positive_total()
    {
        var response = await client.PostAsJsonAsync("/orders", new CreateOrderRequest(" ", 0m), Token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(Token);
        Assert.Contains("customerEmail", body);
        Assert.Contains("total", body);
    }

    [Fact]
    public async Task Get_returns_404_for_unknown_order()
    {
        var response = await client.GetAsync($"/orders/{Guid.NewGuid()}", Token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Order_moves_from_pending_to_paid_to_shipped()
    {
        var order = await CreateOrderAsync();

        var paid = await PostAsync($"/orders/{order.Id}/pay");
        var shipped = await PostAsync($"/orders/{order.Id}/ship");

        Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shipped.StatusCode);
        Assert.Equal("Shipped", (await ReadOrderAsync(shipped)).Status);
    }

    [Fact]
    public async Task Shipping_a_pending_order_returns_409()
    {
        var order = await CreateOrderAsync();

        var response = await PostAsync($"/orders/{order.Id}/ship");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Cancel_paid_order_returns_refund_and_cancellation_data()
    {
        var order = await CreateOrderAsync(250m);
        await PostAsync($"/orders/{order.Id}/pay");

        var response = await CancelAsync(order.Id, "Out of stock");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var cancelled = await ReadOrderAsync(response);
        Assert.Equal("Cancelled", cancelled.Status);
        Assert.Equal(250m, cancelled.RefundAmount);
        Assert.Equal("Out of stock", cancelled.CancellationReason);
        Assert.Equal(factory.Clock.Now, cancelled.CancelledAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public async Task Cancel_without_reason_returns_400(string? reason)
    {
        var order = await CreateOrderAsync();

        var response = await CancelAsync(order.Id, reason);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("reason", await response.Content.ReadAsStringAsync(Token));
    }

    [Fact]
    public async Task Cancel_unknown_order_returns_404()
    {
        var response = await CancelAsync(Guid.NewGuid(), "Duplicate order");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Cancel_shipped_order_returns_409_and_keeps_status()
    {
        var order = await CreateOrderAsync();
        await PostAsync($"/orders/{order.Id}/pay");
        await PostAsync($"/orders/{order.Id}/ship");

        var response = await CancelAsync(order.Id, "Too late");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var current = await client.GetFromJsonAsync<OrderResponse>($"/orders/{order.Id}", Token);
        Assert.Equal("Shipped", current!.Status);
    }

    [Fact]
    public async Task Repeated_cancel_returns_200_without_a_second_refund()
    {
        var order = await CreateOrderAsync(250m);
        await PostAsync($"/orders/{order.Id}/pay");
        var first = await ReadOrderAsync(await CancelAsync(order.Id, "Out of stock"));

        factory.Clock.Now = factory.Clock.Now.AddMinutes(5);
        var response = await CancelAsync(order.Id, "Clicked twice");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var second = await ReadOrderAsync(response);
        Assert.Equal(250m, second.RefundAmount);
        Assert.Equal(first.CancelledAt, second.CancelledAt);
        Assert.Equal("Out of stock", second.CancellationReason);
    }

    [Fact]
    public async Task Paying_a_cancelled_order_returns_409()
    {
        var order = await CreateOrderAsync();
        await CancelAsync(order.Id, "Duplicate order");

        var response = await PostAsync($"/orders/{order.Id}/pay");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private Task<HttpResponseMessage> CancelAsync(Guid id, string? reason) =>
        client.PostAsJsonAsync($"/orders/{id}/cancel", new CancelOrderRequest(reason), Token);

    private async Task<OrderResponse> CreateOrderAsync(decimal total = 100m)
    {
        var response = await client.PostAsJsonAsync(
            "/orders", new CreateOrderRequest("ana@example.com", total), Token);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await ReadOrderAsync(response);
    }

    private Task<HttpResponseMessage> PostAsync(string url) => client.PostAsync(url, content: null, Token);

    private static async Task<OrderResponse> ReadOrderAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<OrderResponse>(Token)
        ?? throw new InvalidOperationException("Empty response body.");
}
