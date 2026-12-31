namespace OrderFlow.Contracts.Shipping;

public sealed record ShippingQuoteResponse(
    string PostalCode,
    decimal Amout,
    string Currency
);
