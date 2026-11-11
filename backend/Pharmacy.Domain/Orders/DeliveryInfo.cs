using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Orders;

public class DeliveryInfo : IPrototype<DeliveryInfo>
{
    private DeliveryInfo()
    {
    }

    public DeliveryMethod Method { get; private set; }
    public string? City { get; private set; }
    public string? Address { get; private set; }
    public int? PharmacyId { get; private set; }
    public string RecipientName { get; private set; } = string.Empty;
    public string RecipientPhone { get; private set; } = string.Empty;

    public static DeliveryInfo Courier(string city, string address, string recipientName, string recipientPhone)
    {
        if (string.IsNullOrWhiteSpace(city)) throw new DomainException("Вкажіть місто доставки.");
        if (string.IsNullOrWhiteSpace(address)) throw new DomainException("Вкажіть адресу доставки.");
        return new DeliveryInfo
        {
            Method = DeliveryMethod.Courier,
            City = city.Trim(),
            Address = address.Trim(),
            RecipientName = Required(recipientName, "Вкажіть ім'я отримувача."),
            RecipientPhone = Required(recipientPhone, "Вкажіть телефон отримувача.")
        };
    }

    public static DeliveryInfo Pickup(int pharmacyId, string recipientName, string recipientPhone)
    {
        if (pharmacyId <= 0) throw new DomainException("Оберіть аптеку для самовивозу.");
        return new DeliveryInfo
        {
            Method = DeliveryMethod.Pickup,
            PharmacyId = pharmacyId,
            RecipientName = Required(recipientName, "Вкажіть ім'я отримувача."),
            RecipientPhone = Required(recipientPhone, "Вкажіть телефон отримувача.")
        };
    }

    public DeliveryInfo Clone() => (DeliveryInfo)MemberwiseClone();

    private static string Required(string value, string message) =>
        string.IsNullOrWhiteSpace(value) ? throw new DomainException(message) : value.Trim();
}
