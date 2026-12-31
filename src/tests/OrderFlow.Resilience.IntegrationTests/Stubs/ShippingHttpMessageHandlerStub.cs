namespace OrderFlow.Resilience.IntegrationTests.Stubs; 

internal class ShippingHttpMessageHandlerStub : HttpMessageHandler {
    private readonly Func<HttpRequestMessage, int, CancellationToken, Task<HttpResponseMessage>> messageHandler;

    public ShippingHttpMessageHandlerStub(Func<HttpRequestMessage, int, CancellationToken, Task<HttpResponseMessage>> callback) {
        this.messageHandler = callback;
        this.CallCount = 0;
    }
    public int CallCount { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        this.CallCount++;
        return messageHandler(request, this.CallCount, cancellationToken);
    }
}
