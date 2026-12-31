namespace OrderFlow.Contracts.OrderPreview; 
public sealed record PriceResponse(
    int ProductId,
    decimal Amount,
    string Currency
);
