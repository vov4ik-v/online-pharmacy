using Pharmacy.Domain.Users;

namespace Pharmacy.Application.Auth;

public class UserQueryService(IUserRepository users) : IUserQueryService
{
    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(UserRole? role, CancellationToken ct = default)
    {
        var list = await users.GetAllAsync(role, ct);
        return list.Select(UserMapper.ToDto).ToList();
    }
}
