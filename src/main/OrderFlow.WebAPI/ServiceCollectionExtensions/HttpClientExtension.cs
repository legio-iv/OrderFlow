namespace OrderFlow.WebAPI.ServiceCollectionExtensions {
    public static class HttpClientExtension {
        public static IServiceCollection AddDependencySimulatorHttpClients(this IServiceCollection services, IConfiguration configuration) {
            string catalogBaseAddress = configuration.GetValue<string>("Dependencies:Catalog") ?? throw new InvalidOperationException("'Dependencies:Catalog' configuration value not found");
            services.AddHttpClient("catalog", client => {
                client.BaseAddress = new Uri(catalogBaseAddress);
            });

            string pricingBaseAddress = configuration.GetValue<string>("Dependencies:Pricing") ?? throw new InvalidOperationException("'Dependencies:Pricing' configuration value not found");
            services.AddHttpClient("pricing", client => {
                client.BaseAddress = new Uri(pricingBaseAddress);
            });

            string? inventoryBaseAddress = configuration.GetValue<string>("Dependencies:Inventory") ?? throw new InvalidOperationException("'Dependencies:Inventory' configuration value not found");
            services.AddHttpClient("inventory", client => {
                client.BaseAddress = new Uri(inventoryBaseAddress);
            });

            string? recommendationsBaseAddress = configuration.GetValue<string>("Dependencies:Recommendations") ?? throw new InvalidOperationException("'Dependencies:Recommendations' configuration value not found");
            services.AddHttpClient("recommendations", client => {
                client.BaseAddress = new Uri(recommendationsBaseAddress);
            });
            return services;
        }
    }
}
