using Microsoft.AspNetCore.Http.HttpResults;

namespace OrderApi.Orders;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/orders");

        orders.MapPost("/", CreateOrder);
        orders.MapGet("/{id:guid}", GetOrder);
        orders.MapPost("/{id:guid}/pay", PayOrder);
        orders.MapPost("/{id:guid}/ship", ShipOrder);

        return app;
    }

    private static Results<Created<OrderResponse>, ValidationProblem> CreateOrder(
        CreateOrderRequest request, IOrderRepository repository, TimeProvider clock)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(request.CustomerEmail))
            errors["customerEmail"] = ["The customer email is required."];
        if (request.Total <= 0)
            errors["total"] = ["The total must be greater than zero."];
        if (errors.Count > 0)
            return TypedResults.ValidationProblem(errors);

        var order = Order.Create(request.CustomerEmail, request.Total, clock.GetUtcNow());
        repository.Add(order);

        return TypedResults.Created($"/orders/{order.Id}", OrderResponse.From(order));
    }

    private static Results<Ok<OrderResponse>, NotFound> GetOrder(Guid id, IOrderRepository repository) =>
        repository.Find(id) is { } order
            ? TypedResults.Ok(OrderResponse.From(order))
            : TypedResults.NotFound();

    private static Results<Ok<OrderResponse>, NotFound, ProblemHttpResult> PayOrder(
        Guid id, IOrderRepository repository) =>
        ChangeStatus(id, repository, order => order.TryMarkAsPaid(), "paid");

    private static Results<Ok<OrderResponse>, NotFound, ProblemHttpResult> ShipOrder(
        Guid id, IOrderRepository repository) =>
        ChangeStatus(id, repository, order => order.TryMarkAsShipped(), "shipped");

    private static Results<Ok<OrderResponse>, NotFound, ProblemHttpResult> ChangeStatus(
        Guid id, IOrderRepository repository, Func<Order, bool> transition, string targetName)
    {
        var order = repository.Find(id);
        if (order is null)
            return TypedResults.NotFound();

        if (!transition(order))
            return TypedResults.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Invalid status change",
                detail: $"An order in status {order.Status} cannot be {targetName}.");

        return TypedResults.Ok(OrderResponse.From(order));
    }
}
