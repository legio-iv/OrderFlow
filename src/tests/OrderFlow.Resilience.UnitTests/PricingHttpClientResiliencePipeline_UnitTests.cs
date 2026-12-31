using OrderFlow.Resilience.UnitTests.ClassFixtures;
using Polly.Timeout;
using System.Net;

namespace OrderFlow.Resilience.UnitTests; 
public class PricingHttpClientResiliencePipeline_UnitTests : IClassFixture<PricingHttpClientResilienceFixture> {
    private readonly PricingHttpClientResilienceFixture classFixture;
    private readonly HttpClient httpClient;

    public PricingHttpClientResiliencePipeline_UnitTests(PricingHttpClientResilienceFixture classFixture) {
        this.classFixture = classFixture ?? throw new ArgumentException(nameof(classFixture));
        this.httpClient = this.classFixture.PricingHttpClient;
    }

    [Fact]
    public async Task Pricing_WhenRequestThrowsHttpRequestException_ShouldRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;
        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            if(callCount < totalAttempts) {
                throw new HttpRequestException();
            }
            HttpStatusCode httpStatusCode = HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });
        //Act
        var response = await this.classFixture.PricingHttpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(totalAttempts, this.classFixture.HttpMessageHandler.CallCount);
        Assert.Equal( nameof(HttpRequestException), this.classFixture.HttpMessageHandler.Exception?.GetType().Name);
    }

    [Fact]
    public async Task Pricing_WhenRequestThrowsTimeoutRejectedException_ShouldRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            if (callCount < totalAttempts) {
                throw new TimeoutRejectedException();
            }
            HttpStatusCode httpStatusCode = HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.classFixture.PricingHttpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(totalAttempts, this.classFixture.HttpMessageHandler.CallCount);
        Assert.Equal(nameof(TimeoutRejectedException), this.classFixture.HttpMessageHandler.Exception?.GetType().Name);
    }

    [Fact]
    public async Task Pricing_WhenRequestThrowsTimeoutException_ShouldNotRetry() {
        //Arrange
        Exception exception = new TimeoutException();

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            if (callCount == 1) {
                throw exception;
            }
            HttpStatusCode httpStatusCode = HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act

        //Assert
        await Assert.ThrowsAsync<TimeoutException>(() => this.classFixture.PricingHttpClient.GetAsync("/invoke"));
        Assert.Equal(1, this.classFixture.HttpMessageHandler.CallCount);
        Assert.Equal(exception.GetType(), this.classFixture.HttpMessageHandler.Exception.GetType());
    }

    [Fact]
    public async Task Pricing_WhenResponseReturnsRequestTimeoutHttpStatusCode_ShouldRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;

        this.classFixture.HttpMessageHandler.SetHandler ((request, callCount, ct) => {
            HttpStatusCode httpStatusCode = callCount < totalAttempts ? HttpStatusCode.RequestTimeout : HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.classFixture.PricingHttpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(totalAttempts, this.classFixture.HttpMessageHandler.CallCount);
    }

    [Fact]
    public async Task Pricing_WhenRequestThrowsInvalidOperationException_ShouldNotRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;
        Exception exception = new InvalidOperationException();

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            if (callCount < totalAttempts) {
                throw exception;
            }
            HttpStatusCode httpStatusCode = HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act

        //Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => this.classFixture.PricingHttpClient.GetAsync("/invoke"));
        Assert.Equal(1, this.classFixture.HttpMessageHandler.CallCount);
        Assert.Equal(exception.GetType(), this.classFixture.HttpMessageHandler.Exception.GetType());
    }

    [Fact]
    public async Task Pricing_WhenRequestThrowsArgumentException_ShouldNotRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;
        Exception exception = new ArgumentException();

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            if (callCount < totalAttempts) {
                throw exception;
            }
            HttpStatusCode httpStatusCode = HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act

        //Assert
        await Assert.ThrowsAsync<ArgumentException>(() => this.classFixture.PricingHttpClient.GetAsync("/invoke"));
        Assert.Equal(1, this.classFixture.HttpMessageHandler.CallCount);
        Assert.Equal(exception.GetType(), this.classFixture.HttpMessageHandler.Exception.GetType());
    }
    [Fact]
    public async Task Pricing_WhenResponseReturnsTooManyRequestHttpStatusCode_ShouldRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            HttpStatusCode httpStatusCode = callCount < totalAttempts ? HttpStatusCode.TooManyRequests : HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.classFixture.PricingHttpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(totalAttempts, this.classFixture.HttpMessageHandler.CallCount);
    }

    [Fact]
    public async Task Pricing_WhenResponseReturnsBadGatewayHttpStatusCode_ShouldRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            HttpStatusCode httpStatusCode = callCount < totalAttempts ? HttpStatusCode.BadGateway : HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.classFixture.PricingHttpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(totalAttempts, this.classFixture.HttpMessageHandler.CallCount);
    }

    [Fact]
    public async Task Pricing_WhenResponseReturnsServiceUnavailableHttpStatusCode_ShouldRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            HttpStatusCode httpStatusCode = callCount < totalAttempts ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.classFixture.PricingHttpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(totalAttempts, this.classFixture.HttpMessageHandler.CallCount);
    }
    [Fact]
    public async Task Pricing_WhenResponseReturnsGatewayTimeoutHttpStatusCode_ShouldRetry() {
        //Arrange
        int retryAttempts = 2;
        int totalAttempts = retryAttempts + 1;

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            HttpStatusCode httpStatusCode = callCount < totalAttempts ? HttpStatusCode.GatewayTimeout : HttpStatusCode.OK;
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'ok'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.classFixture.PricingHttpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(totalAttempts, this.classFixture.HttpMessageHandler.CallCount);
    }

    [Fact]
    public async Task Pricing_WhenResponseReturnsBadRequestHttpStatusCode_ShouldNotRetry() {
        //Arrange
        HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'bad request'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.classFixture.PricingHttpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(1, this.classFixture.HttpMessageHandler.CallCount);
    }

    [Fact]
    public async Task Pricing_WhenResponseReturnsForbiddenHttpStatusCode403_ShouldNotRetry() {
        //Arrange
        HttpStatusCode httpStatusCode = HttpStatusCode.Forbidden;

        this.classFixture.HttpMessageHandler.SetHandler( (request, callCount, ct) => {
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'forbidden'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.classFixture.PricingHttpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(1, this.classFixture.HttpMessageHandler.CallCount);
    }

    [Fact]
    public async Task Pricing_WhenResponseReturnInternalServerErrorHttpStatusCode500_ShouldNotRetry() {
        //Arrange
        HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError;

        this.classFixture.HttpMessageHandler.SetHandler((request, callCount, ct) => {
            var httpResponseMessage = new HttpResponseMessage(httpStatusCode) {
                Content = new StringContent("{'response': 'internal server error'}")
            };
            return Task.FromResult(httpResponseMessage);
        });

        //Act
        var response = await this.httpClient.GetAsync("/invoke");

        //Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(1, this.classFixture.HttpMessageHandler.CallCount);
    }

}
