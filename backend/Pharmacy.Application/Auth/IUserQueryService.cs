using Pharmacy.Domain.Users;

namespace Pharmacy.Application.Auth;

public interface IUserQueryService
{
    Task<IReadOnlyList<UserDto>> GetUsersAsync(UserRole? role, CancellationToken ct = default);
}
