namespace OrderFlow.Contracts.OrderPreview; 
public sealed record RecommendationsResponse(
    int ProductId,
    IReadOnlyList<int> RecommendedProductIds
);
