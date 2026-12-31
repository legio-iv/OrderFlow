using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using OrderFlow.Resilience.ConfigSettings;
using Polly;
using Polly.Retry;
using Polly.Timeout;
using System.Net;

namespace OrderFlow.Resilience; 
public static class OrderFlowResilienceExtensions {
    public static IServiceCollection AddHttpClientResilienceStrategies(this IServiceCollection services, IConfiguration configuration) {
        AddCatalogHttpClient(services, configuration);
        AddPricingHttpClientWithResilienceStrategies(services, configuration);
        AddRecommendationsHttpClient(services, configuration);
        AddInventoryHttpClient(services, configuration);
        AddShippingHttpClientWithResilienceStrategies(services, configuration);
        AddPaymentHttpClient(services, configuration);
        AddOrderFlowNamedPipelines(services);
        return services;
    }


    // ====================================================================================================
    // ================================= ORDER PREVIEW SERVICE =============================================
    private static void AddCatalogHttpClient(IServiceCollection services, IConfiguration configuration) {
        string catalogBaseAddress = configuration.GetValue<string>("Dependencies:Catalog") ?? throw new InvalidOperationException("'Dependencies:Catalog' configuration value not found");
        services.AddHttpClient("catalog", client => {
            client.BaseAddress = new Uri(catalogBaseAddress);
        });
    }
    
    private static void AddPricingHttpClientWithResilienceStrategies(IServiceCollection services, IConfiguration configuration) {
        string pricingBaseAddress = configuration.GetValue<string>("Dependencies:Pricing") ?? throw new InvalidOperationException("'Dependencies:Pricing' configuration value not found");
        services.AddHttpClient("pricing", client => {
            client.BaseAddress = new Uri(pricingBaseAddress);
        })
        .AddStandardResilienceHandler(options => {
            //The predicate states what Pricing considers a transient technical outcome:
            // MUY IMPORTANTE: 
            // Con este predicado, lo que estoy haciendo es eliminando unos pocos defaults, no añadiendo retrys, porqué?
            // By default, AddStandardResilienceHandler handles :
            // - HTTP 500 and above (5xx), 408 (Request Timeout):, and 429  (Too Many Requests)
            // - HttpRequestException: Network and transport-level failures.
            // - TimeoutRejectedException: Attempt timeouts thrown by the inner timeout strategy in the pipeline
            // Por tanto, en realidad la pipeline solo descarta unos pocos 5xx, como InternalServerError (500)
            options.Retry.ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                 .Handle<HttpRequestException>()
                 .Handle<TimeoutRejectedException>()
                 .HandleResult(response =>
                     response.StatusCode is HttpStatusCode.RequestTimeout or    // (408)
                         HttpStatusCode.TooManyRequests or      // (429)
                         HttpStatusCode.BadGateway or   // (502)
                         HttpStatusCode.ServiceUnavailable or   // (503)
                         HttpStatusCode.GatewayTimeout  // (504)
                 );
            options.Retry.MaxRetryAttempts = 2;
            options.Retry.Delay = TimeSpan.FromMilliseconds(250);
            options.Retry.BackoffType = DelayBackoffType.Exponential;
            options.Retry.UseJitter = true;
            options.Retry.MaxDelay = TimeSpan.FromSeconds(1);
            options.Retry.DisableForUnsafeHttpMethods();
        });
    }
    
    private static void AddRecommendationsHttpClient(IServiceCollection services, IConfiguration configuration) {
        string? recommendationsBaseAddress = configuration.GetValue<string>("Dependencies:Recommendations") ?? throw new InvalidOperationException("'Dependencies:Recommendations' configuration value not found");
        services.AddHttpClient("recommendations", client => {
            client.BaseAddress = new Uri(recommendationsBaseAddress);
        });
    }
    
    private static void AddInventoryHttpClient(IServiceCollection services, IConfiguration configuration) {
        string? inventoryBaseAddress = configuration.GetValue<string>("Dependencies:Inventory") ?? throw new InvalidOperationException("'Dependencies:Inventory' configuration value not found");
        services.AddHttpClient("inventory", client => {
            client.BaseAddress = new Uri(inventoryBaseAddress);
        });
    }
    // ====================================================================================================

    //Retries for Response Header 'Retry-After'...
    public static void AddShippingHttpClientWithResilienceStrategies(IServiceCollection services, IConfiguration configuration) {
        string? shippingBaseAddress = configuration.GetValue<string>("Dependencies:Shipping") ?? throw new InvalidOperationException("'Dependencies:Shipping' configuration value not found");
        services.AddHttpClient("shipping", httpClient => {
            httpClient.BaseAddress = new Uri(shippingBaseAddress);
        })
        .AddStandardResilienceHandler(options => {
            options.Retry.MaxRetryAttempts = 2;
            options.Retry.ShouldRetryAfterHeader = true;
            options.Retry.DisableForUnsafeHttpMethods();
        });
    }

    public static void AddPaymentHttpClient(IServiceCollection services, IConfiguration configuration) {
        string? paymentBaseAddress = configuration.GetValue<string>("Dependencies:Payment") ?? throw new InvalidOperationException("'Dependencies:Payment' configuration value not found");
        services.AddHttpClient("payment", httpClient => {
            httpClient.BaseAddress = new Uri(paymentBaseAddress);
        });
    }

    public static void AddOrderFlowNamedPipelines(IServiceCollection services) {
        services.AddResiliencePipeline(ResiliencePipelineNames.InventoryRead, builder => {
            builder.AddTimeout(TimeSpan.FromSeconds(3));
        });

        services.AddResiliencePipeline<string, HttpResponseMessage>(ResiliencePipelineNames.PaymentAuthorization, builder => {
            builder.AddRetry(new RetryStrategyOptions<HttpResponseMessage> {
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .HandleResult(response => response.StatusCode is HttpStatusCode.BadGateway
                        or HttpStatusCode.ServiceUnavailable
                        or HttpStatusCode.GatewayTimeout),
                MaxRetryAttempts = 1,
                Delay = TimeSpan.FromMilliseconds(150),
                UseJitter = true,
                OnRetry = args =>
                {
                    Console.WriteLine($"[POLLY RETRY #{args.AttemptNumber}] {args.Outcome.Exception?.GetType().Name ?? args.Outcome.Result?.StatusCode.ToString()}");
                    return ValueTask.CompletedTask;
                }
            });
        });
    }
}
