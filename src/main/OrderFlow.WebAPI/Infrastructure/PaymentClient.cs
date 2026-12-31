using OrderFlow.Contracts.Payments;
using OrderFlow.Resilience.ConfigSettings;
using Polly.Registry;
using System.Net;

namespace OrderFlow.WebAPI.Infrastructure {
    public class PaymentClient {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly ResiliencePipelineProvider<string> resiliencePipelineProvider;
        private readonly ILogger<PaymentClient> logger;

        public PaymentClient(IHttpClientFactory httpClientFactory, ResiliencePipelineProvider<string> resiliencePipelineProvider, ILogger<PaymentClient> logger) {
            this.httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            this.resiliencePipelineProvider = resiliencePipelineProvider ?? throw new ArgumentNullException(nameof(resiliencePipelineProvider));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IResult> AuthorizeAsync(PaymentAuthorizationRequest request, string idempotencyKey, CancellationToken cancellationToken) {
            var httpClient = httpClientFactory.CreateClient("payment");
            var pipeline = this.resiliencePipelineProvider.GetPipeline<HttpResponseMessage>(ResiliencePipelineNames.PaymentAuthorization);
            try {
                using var response = await pipeline.ExecuteAsync(async token => {
                    using var message = new HttpRequestMessage(HttpMethod.Post, "simulator/payments/authorizations") {
                        Content = JsonContent.Create(request)
                    };
                    message.Headers.Add("x-idempotency.key", idempotencyKey);
                    try {
                        return await httpClient.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, token);
                    }
                    catch (Exception) {
                        return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
                    }
                }, cancellationToken);

                response.EnsureSuccessStatusCode();
                var paymentAuthorizationResponse = await response.Content.ReadFromJsonAsync<PaymentAuthorizationResponse>(cancellationToken) ?? throw new InvalidOperationException("Payment returned no response");
                return Results.Ok(paymentAuthorizationResponse);
            }
            catch(Exception exc) {
                return ExceptionsHandler.HandleException(exc, logger, cancellationToken);
            }
        }
    }
}
