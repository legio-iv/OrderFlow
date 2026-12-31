using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OrderFlow.Contracts.OrderPreview;
using OrderFlow.Services.Results;
using System.Net.Http.Json;

namespace OrderFlow.Services; 
public class OrderPreviewService {
    private readonly IHttpClientFactory httpClientFactory;
    private readonly ILogger<OrderPreviewService> logger;

    public OrderPreviewService(IHttpClientFactory httpClientFactory, ILogger<OrderPreviewService> logger) {
        this.httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<OrderPreviewResponse, ProblemDetails>> GetOrderPreviewAsync(int productId, CancellationToken ct) {
        var catalogHttpClient = this.httpClientFactory.CreateClient("catalog");
        var pricingHttpClient = this.httpClientFactory.CreateClient("pricing");
        var inventoryHttpClient = this.httpClientFactory.CreateClient("inventory");
        var recommendationsHttpClient = this.httpClientFactory.CreateClient("recommendations");

        var productTask = FetchAsync<ProductResponse>(catalogHttpClient, $"/simulator/catalog/products/{productId}", "product", ct);
        var pricingTask = FetchAsync<PriceResponse>(pricingHttpClient, $"/simulator/pricing/products/{productId}", "price", ct);
        var inventoryTask = FetchAsync<InventoryResponse>(inventoryHttpClient, $"/simulator/inventory/products/{productId}", "inventory", ct);
        var recommendationsTask = FetchAsync<RecommendationsResponse>(recommendationsHttpClient, $"/simulator/recommendations/products/{productId}", "recommendations", ct);

        var allTasks = Task.WhenAll(productTask, pricingTask, inventoryTask, recommendationsTask );

        var (productData, productProblem) = await productTask;
        var (pricingData, pricingProblem) = await pricingTask;
        var (inventoryData, inventoryProblem) = await inventoryTask;
        var (recommendationsData, recommendationsProblem) = await recommendationsTask;

        var errors = new List<ProblemDetails>(capacity: 4);
        if (productProblem is not null) errors.Add(productProblem);
        if (pricingProblem is not null) errors.Add(pricingProblem);
        if (inventoryProblem is not null) errors.Add(inventoryProblem);
        if (recommendationsProblem is not null) errors.Add(recommendationsProblem);

        OrderPreviewResponse orderPreviewResponse = new(productData, pricingData, inventoryData, recommendationsData);
        return Result<OrderPreviewResponse, ProblemDetails>.Success(orderPreviewResponse, errors);
    }

    private async Task<(T? Data, ProblemDetails? ProblemDetails)> FetchAsync<T>(HttpClient httpClient, string uriPath, string serviceName, CancellationToken cancellationToken) where T : class {
        try {
            var response = await httpClient.GetAsync(uriPath, cancellationToken);
            if (response.IsSuccessStatusCode) {
                var payload = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
                return (payload, null);
            }
            ProblemDetails problemDetails  = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            return (null, problemDetails);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) {
            return (null, new ProblemDetails {
                Status = StatusCodes.Status504GatewayTimeout,
                Title = $"Timeout llamando a {serviceName}",
                Detail = "La llamada excedió el tiempo de espera configurado.",
                Extensions = new Dictionary<string, object> { { "service", serviceName } }
            });
        }
        catch (HttpRequestException ex) {
            return (null, new ProblemDetails {
                Status = StatusCodes.Status502BadGateway,
                Title = $"Fallo de red llamando a {serviceName}",
                Detail = ex.Message
            });
        }
    }
}
