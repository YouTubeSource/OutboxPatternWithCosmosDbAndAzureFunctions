namespace OutboxWithCosmosDb.OrderApi;

public record Order
{
    public required string Id { get; init; }        // same as OrderId — document id
    public required string OrderId { get; init; }   // partition key value
    public string Type { get; } = "Order";
    public required string CustomerId { get; init; }
    public required IReadOnlyList<OrderLine> Items { get; init; }
    public required decimal Total { get; init; }
    public string Status { get; init; } = "Created";
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public record OrderLine(string Sku, int Quantity, decimal UnitPrice);

public record CreateOrderRequest(string CustomerId, IReadOnlyList<OrderLine> Items);