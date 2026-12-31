using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Resilience.ConfigSettings;
using OrderFlow.Resilience.UnitTests.ClassFixtures;
using Polly;
using Polly.Registry;

namespace OrderFlow.Resilience.UnitTests; 
public class PaymentAuthorizationNamedResiliencePipeline_UnitTests : IClassFixture<PaymentHttpClientResilienceFixture> {
    private readonly PaymentHttpClientResilienceFixture classFixture;
    private readonly ResiliencePipeline<HttpResponseMessage> resiliencePipeline;

    public PaymentAuthorizationNamedResiliencePipeline_UnitTests(PaymentHttpClientResilienceFixture classFixture) {
        this.classFixture = classFixture ?? throw new ArgumentException(nameof(classFixture));
        var pipelineProvider = this.classFixture.ServiceProvider.GetRequiredService<ResiliencePipelineProvider<string>>();
        this.resiliencePipeline = pipelineProvider.GetPipeline<HttpResponseMessage>(ResiliencePipelineNames.PaymentAuthorization);
    }
    [Fact]
    public async Task PaymentAuthorization_NotNull_True() {
        Assert.NotNull(this.resiliencePipeline);
    }
}
