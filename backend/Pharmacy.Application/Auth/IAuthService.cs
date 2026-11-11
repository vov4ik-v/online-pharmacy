namespace Pharmacy.Application.Auth;

public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(RegisterCommand command, CancellationToken ct = default);
    Task<AuthResultDto> LoginAsync(LoginCommand command, CancellationToken ct = default);
    Task<UserDto> GetUserAsync(int userId, CancellationToken ct = default);
    Task<UserDto> UpdateProfileAsync(int userId, UpdateProfileCommand command, CancellationToken ct = default);
}
