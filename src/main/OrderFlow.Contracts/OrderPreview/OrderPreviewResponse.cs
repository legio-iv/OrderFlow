using System.Text.Json.Serialization;

namespace OrderFlow.Contracts.OrderPreview;

public sealed record OrderPreviewResponse(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    ProductResponse? Product,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    PriceResponse? Price,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    InventoryResponse? Inventory,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    RecommendationsResponse? Recommendation
);
