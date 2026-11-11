using Pharmacy.Domain.Common;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Domain.Users;

public class User : Entity
{
    private User()
    {
    }

    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public int? PharmacyId { get; private set; }
    public PharmacyStore? Pharmacy { get; private set; }

    public CustomerProfile? CustomerProfile { get; private set; }

    public LoyaltyCard? LoyaltyCard { get; private set; }

    public static User CreateCustomer(string email, string passwordHash, string fullName, string? phone)
    {
        var user = Create(email, passwordHash, fullName, phone, UserRole.Customer);
        user.CustomerProfile = new CustomerProfile();
        user.IssueLoyaltyCard();
        return user;
    }

    public LoyaltyCard IssueLoyaltyCard(CustomerCategory category = CustomerCategory.Regular)
    {
        if (Role != UserRole.Customer) throw new DomainException("Картку лояльності можна видати лише клієнту.");
        if (LoyaltyCard is not null) throw new DomainException("Клієнт уже має картку лояльності.");
        LoyaltyCard = LoyaltyCard.Issue(category);
        return LoyaltyCard;
    }

    public static User CreatePharmacist(string email, string passwordHash, string fullName, string? phone, int pharmacyId)
    {
        if (pharmacyId <= 0) throw new ArgumentOutOfRangeException(nameof(pharmacyId));
        var user = Create(email, passwordHash, fullName, phone, UserRole.Pharmacist);
        user.PharmacyId = pharmacyId;
        return user;
    }

    public static User CreateAdmin(string email, string passwordHash, string fullName) =>
        Create(email, passwordHash, fullName, null, UserRole.Admin);

    public void AssignPharmacy(int pharmacyId)
    {
        if (Role != UserRole.Pharmacist) throw new DomainException("Аптеку можна призначити лише фармацевту.");
        if (pharmacyId <= 0) throw new ArgumentOutOfRangeException(nameof(pharmacyId));
        PharmacyId = pharmacyId;
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    public void ChangePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Хеш пароля не може бути порожнім.", nameof(passwordHash));
        PasswordHash = passwordHash;
    }

    public void UpdateContacts(string fullName, string? phone)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Ім'я не може бути порожнім.", nameof(fullName));
        FullName = fullName.Trim();
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
    }

    private static User Create(string email, string passwordHash, string fullName, string? phone, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email не може бути порожнім.", nameof(email));

        var user = new User
        {
            Email = NormalizeEmail(email),
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
        user.ChangePasswordHash(passwordHash);
        user.UpdateContacts(fullName, phone);
        return user;
    }
}
