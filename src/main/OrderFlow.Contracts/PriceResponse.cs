namespace OrderFlow.Contracts; 
public sealed record PriceResponse(
    int ProductId,
    decimal Amount,
    string Currency
);
