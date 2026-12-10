namespace OrderApi.Orders;

public static class OrderEndpoints
{
    public static void MapOrders(this IEndpointRouteBuilder app)
    {
        app.MapGet("/orders/{id:guid}/total", async (Guid id, OrderService service, CancellationToken cancellationToken) =>
        {
            try
            {
                return Results.Ok(await service.CalculateTotalAsync(id, cancellationToken));
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        });
    }
}
