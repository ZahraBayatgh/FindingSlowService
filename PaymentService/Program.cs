using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using PaymentService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenTelemetry()
    .WithTracing(t =>
    {
        t.AddAspNetCoreInstrumentation()
         .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("PaymentService"))
          .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation()
         .AddOtlpExporter(o => o.Endpoint = new Uri("http://localhost:4317"));
    });
builder.Services.AddDbContext<PaymentDbContext>(opt =>
{
    opt.UseSqlServer(
        "Server=.;Database=PaymentDb;Trusted_Connection=True;TrustServerCertificate=True;");
});
var app = builder.Build();


app.MapPost("/payment", async (PaymentDbContext db) =>
{
    await Task.Delay(500);

    var payment = new Payment
    {
        OrderId = 1,
        Amount = 100,
        Success = true
    };

    db.Payments.Add(payment);

    await db.SaveChangesAsync();

    return Results.Ok();
});
app.Run();