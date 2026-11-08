using Pharmacy.Domain.Users;

namespace Pharmacy.Application.Auth;

public static class UserMapper
{
    public static UserDto ToDto(User user) => new(
        user.Id,
        user.Email,
        user.FullName,
        user.Phone,
        user.Role,
        user.PharmacyId,
        user.CustomerProfile?.DeliveryCity,
        user.CustomerProfile?.DeliveryAddress);
}
