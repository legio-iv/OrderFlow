using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using OrderFlow.Resilience.UnitTests.ClassFixtures;
using System.Net;

namespace OrderFlow.Resilience.UnitTests; 
public class ShippingStandardResiliencePipeline_UnitTests : IClassFixture<ShippingHttpClientResilienceFixture> {
    private readonly ShippingHttpClientResilienceFixture classFixture;
    private readonly HttpClient httpClient;

    public ShippingStandardResiliencePipeline_UnitTests(ShippingHttpClientResilienceFixture classFixture) {
        this.classFixture = classFixture ?? throw new ArgumentException(nameof(classFixture));
        this.httpClient = this.classFixture.ShippingHttpClient;
    }
    [Fact]
    public async Task Shipping_HasRetries_MaxRetryAttempsEqual2() {
        string httpClientName = "shipping";
        var options = this.classFixture.ServiceProvider
            .GetRequiredService<IOptionsMonitor<HttpStandardResilienceOptions>>()
            .Get($"{httpClientName}-standard");

        Assert.Equal(2, options.Retry.MaxRetryAttempts);
        Assert.True(options.Retry.ShouldRetryAfterHeader);

        //Assert.Equal(TimeSpan.FromSeconds(3), options.Retry.Delay);
        //Assert.Equal(DelayBackoffType.Constant, options.Retry.BackoffType);
        //Assert.False(options.Retry.UseJitter);
        //Assert.Equal(TimeSpan.FromSeconds(5), options.AttemptTimeout.Timeout);
        //Assert.Equal(TimeSpan.FromSeconds(20), options.TotalRequestTimeout.Timeout);
        //Assert.Equal(0.2, options.CircuitBreaker.FailureRatio);
    }
    [Fact]
    public async Task Shipping_WhenResponseReturnsTooManyRequestHttpStatusCode429_ShouldRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;

        this.classFixture.HttpMessageHandler.SetHandler((request, callCount, ct) => {
            HttpStatusCode httpStatusCode = callCount < totalAttempts ? HttpStatusCode.TooManyRequests : HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.httpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(totalAttempts, this.classFixture.HttpMessageHandler.CallCount);
    }

    [Fact]
    public async Task Pricing_WhenResponseReturnInternalServerErrorHttpStatusCode500_ShouldRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;

        this.classFixture.HttpMessageHandler.SetHandler((request, callCount, ct) => {
            HttpStatusCode httpStatusCode = callCount < totalAttempts ? HttpStatusCode.InternalServerError : HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.httpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(totalAttempts, this.classFixture.HttpMessageHandler.CallCount);
    }
}
