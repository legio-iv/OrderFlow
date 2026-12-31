namespace OrderFlow.Contracts.Payments;

public sealed record PaymentAuthorizationResponse(
    string AuthorizationId,
    string OrderId,
    decimal Amount,
    string Currency,
    string Status
);
