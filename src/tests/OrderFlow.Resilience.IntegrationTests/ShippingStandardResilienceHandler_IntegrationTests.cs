using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using OrderFlow.Resilience.IntegrationTests.Stubs;
using System.Net;

namespace OrderFlow.Resilience.IntegrationTests {
    public class ShippingStandardResilienceHandler_IntegrationTests {
        [Fact]
        public async Task ShippingPipeline_When_MaxRetryAttempsEqual2() {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> {
                    ["Dependencies:Catalog"] = "https://localhost:7076",
                    ["Dependencies:Pricing"] = "https://localhost:7076",
                    ["Dependencies:Inventory"] = "https://localhost:7076",
                    ["Dependencies:Recommendations"] = "https://localhost:7076",
                    ["Dependencies:Shipping"] = "https://localhost:7076"
                })
                .Build();

            var shippingHttpMessageHandler = new ShippingHttpMessageHandlerStub((request, callCount, ct) => {
                HttpStatusCode httpStatusCode = callCount == 3 ? HttpStatusCode.OK : HttpStatusCode.BadGateway;
                var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                    Content = new StringContent("{'response': 'ok'}")
                };
                return Task.FromResult(httpResponseMessage);
            });

            var services = new ServiceCollection();
            services.AddHttpClientResilienceStrategies(configuration);
            services.ConfigureAll<HttpClientFactoryOptions>(options => {
                options.HttpMessageHandlerBuilderActions.Add(builder => {
                    builder.PrimaryHandler = shippingHttpMessageHandler;
                });
            });

            await using var provider = services.BuildServiceProvider();
            var httpFactory = provider.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpFactory.CreateClient("shipping");

            //Act
            using var response = await httpClient.GetAsync("/simulator/shipping/quotes?postalCode=ewrer");

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(3, shippingHttpMessageHandler.CallCount);
        }
    }
}
