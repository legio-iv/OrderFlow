namespace OrderFlow.Contracts; 
public sealed record RecommendationsResponse(
    int ProductId,
    IReadOnlyList<int> RecommendedProductIds
);
