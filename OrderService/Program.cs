using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OrderService;
using System.Diagnostics;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrderDbContext>(opt =>
{
    opt.UseSqlServer(
        "Server=.;Database=OrderDb;Trusted_Connection=True;TrustServerCertificate=True;");
});

builder.Services.AddHttpClient();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenTelemetry()
    .WithTracing(tracing =>
    {
        tracing
             .SetResourceBuilder(
                ResourceBuilder.CreateDefault()
                    .AddService("OrderService"))
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation()
            .AddOtlpExporter(opt =>
            {
                opt.Endpoint = new Uri("http://localhost:4317");
            });
    });

var app = builder.Build();

app.MapPost("/order", async (
    CreateOrderRequest request,
    OrderDbContext db,
    IHttpClientFactory factory) =>
{
    var http = factory.CreateClient();

    var order = new Order
    {
        ProductId = request.ProductId,
        Quantity = request.Quantity,
        Status = "Processing"
    };

    db.Orders.Add(order);
    await db.SaveChangesAsync();

    // Payment Call
    var paymentResponse = await http.PostAsync(
        "http://localhost:5272/payment",
        null);

    // Inventory Call
    var inventoryResponse = await http.PostAsync(
        "http://localhost:5062/inventory/check",
        null);

    order.Status = "Completed";
    await db.SaveChangesAsync();

    return Results.Ok(order);
});
app.Run();

