using Microsoft.AspNetCore.Mvc;
using OrderFlow.Contracts.Payments;
using OrderFlow.Contracts.Shipping;
using OrderFlow.Resilience;
using OrderFlow.Services;
using OrderFlow.WebAPI.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// =============
// ===Logging ===
string outputTemplate = @"[{Timestamp:HH:mm:ss.fff} {Level:u3}] {Message:lj}{NewLine}{Exception}";
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .WriteTo.Console(outputTemplate: outputTemplate));

// =============
// ===Resiliance ===
builder.Services.AddHttpClientResilienceStrategies(builder.Configuration);
// =============

builder.Services.AddScoped<PaymentClient>();
builder.Services.AddSingleton<OrderPreviewService>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/orders/preview/{productId:int}", async (int productId, OrderPreviewService orderPreviewService, ILogger<Program> logger, CancellationToken ct) => {
    try {
        var result = await orderPreviewService.GetOrderPreviewAsync(productId, ct);
        if (result.IsSuccess) {
            return Results.Ok(result.Value);
        }
        if( result.Errors.Count == 0) {
            return Results.Problem(result.Errors[0]);
        }
        var problemDetails = new ProblemDetails {
            Status = StatusCodes.Status207MultiStatus,
            Title = "One or more downstream calls failed"
        };
        problemDetails.Extensions["data"] = result.Value;
        problemDetails.Extensions["errors"] = result.Errors;
        return Results.Problem(problemDetails);
    }
    catch (Exception exc) {
        return ExceptionsHandler.HandleException( exc, logger, ct);
    }
});

app.MapGet("/shipping/quote/{postalCode}", async (string postalCode, IHttpClientFactory httpClientFactory, ILogger<Program> logger, CancellationToken ct) => {
    var shippingHttpClient = httpClientFactory.CreateClient("shipping");
    try {
        var quote = await shippingHttpClient.GetFromJsonAsync<ShippingQuoteResponse>($"/simulator/shipping/quotes?postalCode={postalCode}", ct);
        return Results.Ok(quote);
    }
    catch(Exception exc) {
        return ExceptionsHandler.HandleException(exc, logger, ct);
    }
});

app.MapPost("/orders/payment/authorize", async (PaymentAuthorizationRequest request, PaymentClient paymentClient, CancellationToken ct) => {
    var idempotencyKey = $"payment-authorization: {request.OrderId}";
    var result = await paymentClient.AuthorizeAsync(request, idempotencyKey, ct);
    return Results.Ok(result);
});

app.Run();
