namespace OrderFlow.Contracts; 
public sealed record InventoryResponse(
    int ProductId,
    int AvailableQuantity
);
