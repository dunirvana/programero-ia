using System.Collections.Concurrent;

namespace OrderApi.Orders;

public interface IOrderRepository
{
    Order? Find(Guid id);
    void Add(Order order);
}

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> orders = new();

    public Order? Find(Guid id) => orders.GetValueOrDefault(id);

    public void Add(Order order) => orders[order.Id] = order;
}
