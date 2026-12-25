using OrderFlow.Contracts;

namespace OrderFlow.WebAPI.Services; 
public class OrderPreviewService {
    private readonly IHttpClientFactory httpClientFactory;
    private readonly ILogger<OrderPreviewService> logger;

    public OrderPreviewService(IHttpClientFactory httpClientFactory, ILogger<OrderPreviewService> logger) {
        this.httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<OrderPreviewResponse> GetPreviewAsync(int productId, CancellationToken ct) {
        var catalogHttpClient = this.httpClientFactory.CreateClient("catalog");
        var pricingHttpClient = this.httpClientFactory.CreateClient("pricing");
        var inventoryHttpClient = this.httpClientFactory.CreateClient("inventory");
        var recommendationsHttpClient = this.httpClientFactory.CreateClient("recommendations");

        var catalogTask = catalogHttpClient.GetFromJsonAsync<ProductResponse>($"/simulator/catalog/products/{productId}", ct);
        var pricingTask = pricingHttpClient.GetFromJsonAsync<PriceResponse>($"/simulator/pricing/products/{productId}", ct);
        var inventoryTask = inventoryHttpClient.GetFromJsonAsync<InventoryResponse>($"/simulator/inventory/products/{productId}", ct);
        var recommendationsTask = recommendationsHttpClient.GetFromJsonAsync<RecommendationsResponse>($"/simulator/recommendations/products/{productId}", ct);

        await Task.WhenAll(catalogTask, pricingTask, inventoryTask, recommendationsTask);

        ProductResponse productResponse = await catalogTask ?? throw new InvalidOperationException("Catalog returned no product");
        PriceResponse priceResponse = await pricingTask ?? throw new InvalidOperationException("Pricing returned no price");
        InventoryResponse inventoryResponse = await inventoryTask ?? throw new InvalidOperationException("Inventory returned no availability");
        RecommendationsResponse recommendationsResponse = await recommendationsTask ?? throw new InvalidOperationException("Recommendatins returned no result");

        return new OrderPreviewResponse(
            productResponse,
            priceResponse,
            inventoryResponse,
            recommendationsResponse
        );
    }
}
