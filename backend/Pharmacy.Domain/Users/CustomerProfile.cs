namespace Pharmacy.Domain.Users;

public class CustomerProfile
{
    public int UserId { get; private set; }
    public User? User { get; private set; }

    public string? DeliveryCity { get; private set; }
    public string? DeliveryAddress { get; private set; }

    public void UpdateDeliveryAddress(string? city, string? address)
    {
        DeliveryCity = string.IsNullOrWhiteSpace(city) ? null : city.Trim();
        DeliveryAddress = string.IsNullOrWhiteSpace(address) ? null : address.Trim();
    }
}
