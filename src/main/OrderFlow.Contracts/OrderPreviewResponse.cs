namespace OrderFlow.Contracts; 
public sealed record OrderPreviewResponse(
    ProductResponse Product,
    PriceResponse Price,
    InventoryResponse Inventory,
    RecommendationsResponse Recommendations
);
