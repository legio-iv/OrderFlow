using OrderFlow.Contracts;
using OrderFlow.WebAPI.ServiceCollectionExtensions;
using OrderFlow.WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDependencySimulatorHttpClients(builder.Configuration);
builder.Services.AddSingleton<OrderPreviewService>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/orders/preview/{productId:int}", async (int productId, OrderPreviewService orderPreviewService, CancellationToken ct) => {
    OrderPreviewResponse orderPreviewResponse = await orderPreviewService.GetPreviewAsync(productId, ct);
    return Results.Ok(orderPreviewResponse);
});

app.Run();
