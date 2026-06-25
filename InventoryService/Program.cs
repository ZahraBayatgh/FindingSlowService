using InventoryService;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenTelemetry()
    .WithTracing(t =>
    {
        t.AddAspNetCoreInstrumentation()
         .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("InventoryService"))
          .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation()
         .AddOtlpExporter(o => o.Endpoint = new Uri("http://localhost:4317"));
    });
builder.Services.AddDbContext<InventoryDbContext>(opt =>
{
    opt.UseSqlServer(
        "Server=.;Database=InventoryDb;Trusted_Connection=True;TrustServerCertificate=True;");
});
var app = builder.Build();
app.MapPost("/inventory/check", async (InventoryDbContext db) =>
{
    await Task.Delay(800); 

    var item = await db.InventoryItems
        .FirstOrDefaultAsync(x => x.ProductId == 1);

    return Results.Ok(item);
});


app.Run();