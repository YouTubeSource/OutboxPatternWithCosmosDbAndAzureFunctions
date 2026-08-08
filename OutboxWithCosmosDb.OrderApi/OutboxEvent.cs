namespace OutboxWithCosmosDb.OrderApi;

// Lives in the SAME container as Order, SAME partition key (orderId),
// so it can be written in the same TransactionalBatch as the order itself.
public record OutboxEvent
{
    public required string Id { get; init; }        // e.g. "outbox-{orderId}"
    public required string OrderId { get; init; }   // partition key value — must match the Order doc
    public string Type { get; } = "OutboxEvent";
    public required string EventType { get; init; }  // "OrderCreated"
    public required object Payload { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    // auto-purge 24h after creation — the relay only ever needs one pass
    public int Ttl { get; } = 86400;
}