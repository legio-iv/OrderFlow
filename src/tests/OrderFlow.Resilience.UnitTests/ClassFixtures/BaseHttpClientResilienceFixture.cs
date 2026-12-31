using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using OrderFlow.Resilience.UnitTests.Stubs;

namespace OrderFlow.Resilience.UnitTests.ClassFixtures; 

public abstract class BaseHttpClientResilienceFixture : IDisposable{
    private readonly Dictionary<string, string?> inMemoryConfigurationCollection = new Dictionary<string, string?> {
        ["Dependencies:Catalog"] = "https://localhost:9999",
        ["Dependencies:Pricing"] = "https://localhost:9999",
        ["Dependencies:Inventory"] = "https://localhost:9999",
        ["Dependencies:Recommendations"] = "https://localhost:9999",
        ["Dependencies:Shipping"] = "https://localhost:9999",
        ["Dependencies:Payment"] = "https://localhost:9999"
    };

    public BaseHttpClientResilienceFixture() {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(this.inMemoryConfigurationCollection)
            .Build();
        this.HttpMessageHandler = new HttpMessageHandlerStub();
        this.Services = new ServiceCollection();
        this.Services.AddHttpClientResilienceStrategies(configuration);
        this.Services.ConfigureAll<HttpClientFactoryOptions>(options => {
            options.HttpMessageHandlerBuilderActions.Add(builder => {
                builder.PrimaryHandler = this.HttpMessageHandler;
            });
        });
        this.ServiceProvider = this.Services.BuildServiceProvider();
        this.HttpClientFactory = this.ServiceProvider.GetRequiredService<IHttpClientFactory>();
    }

    public ServiceCollection Services { get; private set; }
    public ServiceProvider? ServiceProvider { get; private set; }
    public IHttpClientFactory? HttpClientFactory { get; private set; }
    public HttpMessageHandlerStub HttpMessageHandler { get; private set; }

    public void Dispose() {
        this.Services = null;
        this.ServiceProvider?.Dispose();
        this.ServiceProvider = null;
        this.HttpClientFactory = null;
    }
}
