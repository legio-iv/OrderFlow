namespace OrderFlow.Contracts.Payments;

public sealed record PaymentAuthorizationRequest(
    string OrderId,
    decimal Amount,
    string Currency
);
