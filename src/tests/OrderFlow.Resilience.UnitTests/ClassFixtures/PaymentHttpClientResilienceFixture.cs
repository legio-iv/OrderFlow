namespace OrderFlow.Resilience.UnitTests.ClassFixtures; 

public class PaymentHttpClientResilienceFixture : BaseHttpClientResilienceFixture {
    public PaymentHttpClientResilienceFixture() : base() {
        this.PaymentHttpClient = this.HttpClientFactory.CreateClient("payment");
    }
    public HttpClient PaymentHttpClient { get; private set; }
}
