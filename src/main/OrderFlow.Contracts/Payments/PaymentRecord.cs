namespace OrderFlow.Contracts.Payments;

public sealed record PaymentRecord(
    PaymentAuthorizationRequest Request,
    PaymentAuthorizationResponse Response
);
