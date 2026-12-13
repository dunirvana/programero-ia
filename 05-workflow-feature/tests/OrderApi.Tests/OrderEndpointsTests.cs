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
