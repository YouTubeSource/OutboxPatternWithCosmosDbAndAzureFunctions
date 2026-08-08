using Microsoft.Azure.Cosmos;

namespace OutboxWithCosmosDb.OrderApi;

public class OrderService(CosmosClient client)
{
    private readonly Container _container = client.GetContainer("retail", "orders");

    public async Task<Order> CreateOrderWithOutboxEventAsync(CreateOrderRequest request)
    {
        var orderId = Guid.NewGuid().ToString();

        var order = new Order
        {
            Id = orderId,
            OrderId = orderId,
            CustomerId = request.CustomerId,
            Items = request.Items,
            Total = request.Items.Sum(i => i.UnitPrice * i.Quantity)
        };

        var outboxEvent = new OutboxEvent
        {
            Id = $"outbox-{orderId}",
            OrderId = orderId,      // same partition key as the order
            EventType = "OrderCreated",
            Payload = order
        };

        // Both writes land together, or neither does.
        // If this throws, the client sees a 5xx and no order exists — no partial state.
        await _container.CreateTransactionalBatch(new PartitionKey(orderId))
            .CreateItem(order)
            .CreateItem(outboxEvent)
            .ExecuteAsync();

        return order;
    }
}