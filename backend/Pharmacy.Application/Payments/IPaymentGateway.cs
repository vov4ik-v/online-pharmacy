namespace Pharmacy.Application.Payments;

public record PaymentCharge(string OrderNumber, decimal Amount, string CardNumber, string CardHolder);

public record PaymentResult(bool Succeeded, string? TransactionId, string? Error)
{
    public static PaymentResult Success(string transactionId) => new(true, transactionId, null);
    public static PaymentResult Failure(string error) => new(false, null, error);
}

public interface IPaymentGateway
{
    Task<PaymentResult> ChargeAsync(PaymentCharge charge, CancellationToken ct = default);
    Task<PaymentResult> RefundAsync(string transactionId, decimal amount, CancellationToken ct = default);
}
