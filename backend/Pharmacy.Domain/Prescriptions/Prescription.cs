using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Prescriptions;

public class Prescription : Entity
{
    private Prescription()
    {
    }

    public int UserId { get; private set; }
    public string Number { get; private set; } = string.Empty;
    public string DoctorName { get; private set; } = string.Empty;
    public string? Note { get; private set; }
    public DateOnly IssuedOn { get; private set; }
    public DateOnly ValidUntil { get; private set; }
    public PrescriptionStatus Status { get; private set; }
    public string? ReviewComment { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Prescription Create(int userId, string number, string doctorName, DateOnly issuedOn, DateOnly validUntil, string? note)
    {
        if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
        if (string.IsNullOrWhiteSpace(number)) throw new DomainException("Вкажіть номер рецепта.");
        if (string.IsNullOrWhiteSpace(doctorName)) throw new DomainException("Вкажіть лікаря, який виписав рецепт.");
        if (validUntil < issuedOn) throw new DomainException("Термін дії рецепта не може закінчуватися раніше дати виписки.");

        return new Prescription
        {
            UserId = userId,
            Number = number.Trim(),
            DoctorName = doctorName.Trim(),
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            IssuedOn = issuedOn,
            ValidUntil = validUntil,
            Status = PrescriptionStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool IsValidOn(DateOnly date) => Status != PrescriptionStatus.Rejected && date >= IssuedOn && date <= ValidUntil;

    public void Approve()
    {
        Status = PrescriptionStatus.Approved;
        ReviewComment = null;
    }

    public void Reject(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new DomainException("Вкажіть причину відхилення рецепта.");
        Status = PrescriptionStatus.Rejected;
        ReviewComment = reason.Trim();
    }
}
