namespace OrderFlow.Resilience.UnitTests.ClassFixtures;

public class ShippingHttpClientResilienceFixture : BaseHttpClientResilienceFixture {
    public ShippingHttpClientResilienceFixture() : base(){
        this.ShippingHttpClient = this.HttpClientFactory.CreateClient("shipping");
    }
    public HttpClient ShippingHttpClient { get; private set; }
}
