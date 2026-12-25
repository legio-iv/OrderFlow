using OrderFlow.Contracts;

namespace OrderFlow.DependencySimulator.WebAPI.ApiEndpointsExtensions; 
public static class SimulatorEndpointsExtension {
    public static RouteGroupBuilder MapSimulatorEndpoints(this WebApplication webApplication) {
        var simulatorGroup = webApplication.MapGroup("/simulator");

        simulatorGroup.MapGet("/catalog/products/{productId:int}", async (int productId) => {
            return Results.Ok(new ProductResponse(
                ProductId: productId,
                Name: $"Product {productId}"
            ));
        });

        simulatorGroup.MapGet("/inventory/products/{productId:int}", async (int productId) => {
            return Results.Ok(new InventoryResponse(
                ProductId: productId,
                AvailableQuantity: 10
            ));
        });

        simulatorGroup.MapGet("/recommendations/products/{productId:int}", async (int productId) => {
            return Results.Ok(new RecommendationsResponse(
                ProductId: productId,
                RecommendedProductIds: [2,4,6]
            ));
        });

        simulatorGroup.MapGet("/pricing/products/{productId:int}", async (int productId, IConfiguration configuration, CancellationToken ct) => {
            var delayMs = configuration.GetValue<int>("Faults:Pricing:delayMs");
            var statusCode = configuration.GetValue<int>("Faults:Pricing:statusCode");
            if(delayMs > 0) {
                await Task.Delay(delayMs);
            }
            if (statusCode != StatusCodes.Status200OK) {
                return Results.StatusCode(statusCode);
            }
            return Results.Ok(new PriceResponse(
                ProductId: productId,
                Amount: 300,
                Currency: "EUR"
            ));
        });
        return simulatorGroup;
    }
}
