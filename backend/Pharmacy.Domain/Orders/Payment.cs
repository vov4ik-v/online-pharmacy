using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Orders;

public class Payment : Entity
{
    private Payment()
    {
    }

    public Payment(PaymentMethod method, decimal amount)
    {
        if (amount < 0) throw new DomainException("Сума оплати не може бути від'ємною.");
        Method = method;
        Amount = amount;
        Status = PaymentStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public int OrderId { get; private set; }
    public PaymentMethod Method { get; private set; }
    public PaymentStatus Status { get; private set; }
    public decimal Amount { get; private set; }
    public string? TransactionId { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? PaidAt { get; private set; }

    public void MarkPaid(string transactionId)
    {
        if (Status != PaymentStatus.Pending) throw new DomainException("Оплату вже оброблено.");
        Status = PaymentStatus.Paid;
        TransactionId = transactionId;
        PaidAt = DateTime.UtcNow;
    }

    public void MarkFailed(string reason)
    {
        if (Status != PaymentStatus.Pending) throw new DomainException("Оплату вже оброблено.");
        Status = PaymentStatus.Failed;
        FailureReason = reason;
    }

    public void MarkRefunded()
    {
        if (Status != PaymentStatus.Paid) throw new DomainException("Повернути можна лише проведену оплату.");
        Status = PaymentStatus.Refunded;
    }
}
