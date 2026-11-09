using Microsoft.Extensions.Logging;
using Pharmacy.Application.Payments;
using Pharmacy.Infrastructure.Payments.FakeBank;

namespace Pharmacy.Infrastructure.Payments;

public class FakeBankPaymentGatewayAdapter(FakeBankClient bank, ILogger<FakeBankPaymentGatewayAdapter> logger) : IPaymentGateway
{
    public async Task<PaymentResult> ChargeAsync(PaymentCharge charge, CancellationToken ct = default)
    {
        var response = await bank.AuthorizeAndCaptureAsync(new FakeBankPaymentRequest
        {
            MerchantReference = charge.OrderNumber,
            AmountMinor = ToMinor(charge.Amount),
            Pan = charge.CardNumber,
            HolderName = charge.CardHolder
        }, ct);

        logger.LogInformation("Оплата замовлення {Order}: {Status} {Message}", charge.OrderNumber, response.Status, response.Message);

        return response.Status == FakeBankStatus.Approved
            ? PaymentResult.Success(response.Rrn!)
            : PaymentResult.Failure(Translate(response.Status));
    }

    public async Task<PaymentResult> RefundAsync(string transactionId, decimal amount, CancellationToken ct = default)
    {
        var response = await bank.ReverseAsync(transactionId, ToMinor(amount), ct);
        return response.Status == FakeBankStatus.Approved
            ? PaymentResult.Success(transactionId)
            : PaymentResult.Failure(Translate(response.Status));
    }

    private static long ToMinor(decimal amount) => (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);

    private static string Translate(FakeBankStatus status) => status switch
    {
        FakeBankStatus.Declined => "Банк відхилив оплату: недостатньо коштів.",
        FakeBankStatus.InvalidCard => "Невірний номер картки.",
        FakeBankStatus.NotFound => "Транзакцію не знайдено.",
        _ => "Оплата не пройшла."
    };
}
