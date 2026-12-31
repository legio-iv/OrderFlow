using OrderFlow.Contracts.OrderPreview;
using OrderFlow.Contracts.Payments;
using OrderFlow.Contracts.Shipping;

namespace OrderFlow.DependencySimulator.WebAPI.ApiEndpointsExtensions; 
public static class SimulatorEndpointsExtension {
    private static int pricingRequestCount = 0;
    private static int shippingRequestCount = 0;
    private static ILogger logger;
    private static object paymentLock = new object();
    private static IDictionary<string, PaymentRecord> paymentRecords = new Dictionary<string, PaymentRecord>(StringComparer.Ordinal);

    private static bool flag = true;

    public static RouteGroupBuilder MapSimulatorEndpoints(this WebApplication webApplication, ILogger logger) {
        SimulatorEndpointsExtension.logger = logger;
        var simulatorGroup = webApplication.MapGroup("/simulator");

        simulatorGroup.MapGet("/catalog/products/{productId:int}", async (int productId) => {
            //  0000000000000000000000000
            //  000000    QUITAR    0000000
            if (flag) {
                //throw new HttpRequestException();
                return Results.Problem(
                    title: "Unauthorized",
                    detail: "User not authenticated",
                    statusCode: StatusCodes.Status401Unauthorized,
                    extensions: new Dictionary<string, object?> { { "service", "catalog"} }
                );
            }
            //  0000000000000000000000000
            return Results.Ok(new ProductResponse(
                ProductId: productId,
                Name: $"Product {productId}"
            ));
        });

        simulatorGroup.MapGet("/inventory/products/{productId:int}", async (int productId) => {
            //  0000000000000000000000000
            //  000000    QUITAR    0000000
            if (flag) {
                return Results.Problem(
                    title: "Not Found",
                    detail: $"Product with id '{productId * 10}' not found",
                    statusCode: StatusCodes.Status404NotFound
                );
            }
            //  0000000000000000000000000

            return Results.Ok(new InventoryResponse(
                ProductId: productId,
                AvailableQuantity: 10
            ));
        });

        simulatorGroup.MapGet("/recommendations/products/{productId:int}", async (int productId) => {
            //  0000000000000000000000000
            //  000000    QUITAR    0000000
            if (flag) {
                return Results.Problem(
                    title: "Bad Request",
                    detail: "Invalid Product request",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }
            //  0000000000000000000000000

            return Results.Ok(new RecommendationsResponse(
                ProductId: productId,
                RecommendedProductIds: [2,4,6]
            ));
        });

        simulatorGroup.MapGet("/pricing/products/{productId:int}", async (int productId, IConfiguration configuration, CancellationToken ct) => {
            var requestCount = Interlocked.Increment(ref pricingRequestCount);
            logger.LogInformation("Pricing request {RequestCount} for {ProductId}", requestCount, productId);

            var delayMs = configuration.GetValue<int>("Faults:Pricing:delayMs");
            var statusCode = configuration.GetValue<int>("Faults:Pricing:statusCode");
            var failFirstRequest = configuration.GetValue<int>("Faults:Pricing:failFirstRequest");
            var transientStatusCode = configuration.GetValue<int>("Faults:Pricing:transientStatusCode");

            if( requestCount < failFirstRequest) {
                return Results.Problem(
                    title: "Sintetic",
                    detail: "Sintetic response",
                    statusCode: transientStatusCode
                );
            }
            if (delayMs > 0) {
                await Task.Delay(delayMs);
            }
            if (statusCode != StatusCodes.Status200OK) {
                return Results.Problem(
                    title: "Sintetic",
                    detail: "Sintetic response",
                    statusCode: statusCode
                );
            }
            return Results.Ok(new PriceResponse(
                ProductId: productId,
                Amount: 300,
                Currency: "EUR"
            ));
        });

        simulatorGroup.MapGet("/shipping/quotes", async (string postalCode, HttpContext httpContext, IConfiguration configuration) => {
            var requestCount = Interlocked.Increment(ref shippingRequestCount);
            var throtleFirstRequest = configuration.GetValue<int>("Faults:Shipping:ThrotleFirstRequest");
            logger.LogInformation("Request Count: {RequestCount}", requestCount);

            if (requestCount <= throtleFirstRequest) {
                var retryAfterSeconds = configuration.GetValue<int>("Faults:Shipping:RetryAfterHeaderSeconds");
                httpContext.Response.Headers.RetryAfter = retryAfterSeconds.ToString();
                return Results.StatusCode(StatusCodes.Status429TooManyRequests);
            }

            return Results.Ok(new ShippingQuoteResponse(
                postalCode,
                200.50m,
                "EUR"
            ));
        });

        simulatorGroup.MapPost("/payments/authorizations", async(PaymentAuthorizationRequest request, HttpContext httpContext, IConfiguration configuration)=>{
            var idempotencyKey = httpContext.Request.Headers["x-idempotency.key"].ToString();
            if (string.IsNullOrWhiteSpace(idempotencyKey)) {
                return Results.BadRequest(new {
                    message = "Idempotency-Key is required"
                });
            }
            PaymentAuthorizationResponse response;
            var created = false;
            lock (paymentLock) {
                if(paymentRecords.TryGetValue(idempotencyKey, out var existing)) {
                    if(existing.Request != request) {
                        //return Results.Problem(
                        //    title: "Idempotency key already used with a different request"
                        ////statusCode: (int)HttpStatusCode.Conflict
                        //); 
                        return Results.Conflict(
                            "Idempotency key already used with a different request"
                        //statusCode: (int)HttpStatusCode.Conflict
                        );
                    }
                    response = existing.Response;
                }
                else {
                    response = new PaymentAuthorizationResponse(
                        Guid.NewGuid().ToString("N"),

                        request.OrderId,
                        request.Amount,
                        request.Currency,
                        "Authorized"
                    );
                    paymentRecords[idempotencyKey] = new PaymentRecord(request, response);
                    created = true;
                }
            }

            var abortAfterCommit = configuration.GetValue<bool>("Faults:Payment:AbortAfterCommit");
            if(created && abortAfterCommit) {
                httpContext.Abort();
                return Results.Empty;
            }
            return Results.Ok(response);
        });

        return simulatorGroup;
    }
}
