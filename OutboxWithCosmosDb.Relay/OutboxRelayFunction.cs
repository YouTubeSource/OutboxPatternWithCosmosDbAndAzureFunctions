using System.Text;
using System.Text.Json;
using Azure.Storage.Queues;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace OutboxWithCosmosDb.Relay;

public class OutboxRelayFunction(QueueClient queueClient, ILogger<OutboxRelayFunction> logger)
{
    [Function("OutboxRelay")]
    public async Task RunAsync(
        [CosmosDBTrigger(
            databaseName: "retail",
            containerName: "orders",
            Connection = "COSMOS_ENDPOINT",
            LeaseContainerName = "orders-leases",
            CreateLeaseContainerIfNotExists = false)]
        IReadOnlyList<OutboxDocument> changes)
    {
        foreach (var doc in changes)
        {
            // Order docs ride the same change feed — skip everything but outbox events
            if (doc.Type != "OutboxEvent")
                continue;

            var message = JsonSerializer.Serialize(new
            {
                doc.Id,
                doc.EventType,
                doc.Payload,
                doc.CreatedAt
            });

            // Queue storage requires base64 message bodies
            var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));
            await queueClient.SendMessageAsync(encoded);

            logger.LogInformation("Relayed {EventType} for order {OrderId}", doc.EventType, doc.OrderId);
        }
    }
}

public record OutboxDocument
{
    public string Id { get; init; } = "";
    public string OrderId { get; init; } = "";
    public string Type { get; init; } = "";
    public string? EventType { get; init; }
    public object? Payload { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}