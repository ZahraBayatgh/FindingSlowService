using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

builder.Services.AddOpenTelemetry()
    .WithTracing(t =>
    {
        t.AddAspNetCoreInstrumentation()
         .AddHttpClientInstrumentation()
         .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Gateway"))
         .AddOtlpExporter(o => o.Endpoint = new Uri("http://localhost:4317"));
    });

var app = builder.Build();

app.MapPost("/order", async (HttpClient http) =>
{
    var res = await http.PostAsync("http://localhost:5136/order", null);
    return await res.Content.ReadAsStringAsync();
});

app.Run();