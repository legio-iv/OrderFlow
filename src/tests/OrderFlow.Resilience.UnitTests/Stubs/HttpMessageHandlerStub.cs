namespace OrderFlow.Resilience.UnitTests.Stubs;

public class HttpMessageHandlerStub : HttpMessageHandler {
    private Func<HttpRequestMessage, int, CancellationToken, Task<HttpResponseMessage>>? messageHandler;
    public int CallCount { get; private set; } = 0;
    public Exception? Exception { get; private set; } = default;

    public void SetHandler(Func<HttpRequestMessage, int, CancellationToken, Task<HttpResponseMessage>>? messageHandler) {
        this.Reset();
        this.messageHandler = messageHandler;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        if(this.messageHandler is null) {
            throw new ArgumentException(nameof(messageHandler));
        }
        this.CallCount++;
        try {
            return await this.messageHandler(request, this.CallCount, cancellationToken);
        }
        catch(Exception exc) {
            this.Exception = exc;
            throw;
        }
    }
    private void Reset() {
        this.Exception = default;
        this.CallCount = 0;
        this.messageHandler = null;
    }
}
