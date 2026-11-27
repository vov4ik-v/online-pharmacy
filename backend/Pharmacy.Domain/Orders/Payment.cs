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
    public DateTime CreatedAt { get; private set; }
    public DateTime? PaidAt { get; private set; }

    public void MarkPaid()
    {
        if (Status != PaymentStatus.Pending) throw new DomainException("Оплату вже оброблено.");
        Status = PaymentStatus.Paid;
        PaidAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == PaymentStatus.Paid) throw new DomainException("Отриману оплату не можна скасувати.");
        Status = PaymentStatus.Cancelled;
    }
}
