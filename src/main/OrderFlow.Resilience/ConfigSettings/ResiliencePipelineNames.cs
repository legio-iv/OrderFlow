namespace OrderFlow.Resilience.ConfigSettings; 
public static class ResiliencePipelineNames {
    public static string CatalogRead = "catalog-read";
    public static string PricingRead = "pricing-read";
    public static string InventoryRead = "inventory-read";
    public static string PaymentAuthorization = "payment-authorization";
}
