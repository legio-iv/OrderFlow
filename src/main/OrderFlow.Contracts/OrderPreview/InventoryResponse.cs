namespace OrderFlow.Contracts.OrderPreview; 
public sealed record InventoryResponse(
    int ProductId,
    int AvailableQuantity
);
