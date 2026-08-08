using Microsoft.Azure.Cosmos;
using OutboxWithCosmosDb.OrderApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton(_ =>
{
    var endpoint = builder.Configuration["COSMOS_ENDPOINT"]
                   ?? throw new InvalidOperationException("COSMOS_ENDPOINT missing");

    return new CosmosClient(endpoint, new CosmosClientOptions
    {
        SerializerOptions = new() { PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase }
    });
});

builder.Services.AddSingleton<OrderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/orders", async (CreateOrderRequest request, OrderService orders) =>
{
    var order = await orders.CreateOrderWithOutboxEventAsync(request);
    return Results.Created($"/orders/{order.OrderId}", order);
});

app.UseHttpsRedirection();

app.Run();
