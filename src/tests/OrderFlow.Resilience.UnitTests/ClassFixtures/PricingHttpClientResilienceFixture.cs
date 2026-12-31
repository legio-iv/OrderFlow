namespace OrderFlow.Resilience.UnitTests.ClassFixtures;

public class PricingHttpClientResilienceFixture : BaseHttpClientResilienceFixture {
    public PricingHttpClientResilienceFixture() :base(){
        this.PricingHttpClient = this.HttpClientFactory.CreateClient("pricing");
    }
    public HttpClient PricingHttpClient { get; private set; }
}
