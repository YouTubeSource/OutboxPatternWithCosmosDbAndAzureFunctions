using Azure.Monitor.OpenTelemetry.Exporter;
using Azure.Storage.Queues;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        var storageQueueEndpoint = context.Configuration["STORAGE_QUEUE_ENDPOINT"]
                                           ?? throw new InvalidOperationException("STORAGE_QUEUE_ENDPOINT missing");

        services.AddSingleton(sp => new QueueClient(
            storageQueueEndpoint,
            "order-events"));
    })
    .Build();

host.Run();
