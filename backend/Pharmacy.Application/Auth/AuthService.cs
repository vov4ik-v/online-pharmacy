using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Users;

namespace Pharmacy.Application.Auth;

public class AuthService(IUserRepository users, IPasswordHasher passwordHasher, ITokenService tokens) : IAuthService
{
    private const string InvalidCredentials = "Невірний email або пароль.";

    public async Task<AuthResultDto> RegisterAsync(RegisterCommand command, CancellationToken ct = default)
    {
        var email = User.NormalizeEmail(command.Email);
        if (await users.EmailExistsAsync(email, ct))
            throw new ConflictException("Користувач з таким email вже зареєстрований.");

        var user = User.CreateCustomer(email, passwordHasher.Hash(command.Password), command.FullName, command.Phone);

        await users.AddAsync(user, ct);
        await users.SaveChangesAsync(ct);

        return CreateResult(user);
    }

    public async Task<AuthResultDto> LoginAsync(LoginCommand command, CancellationToken ct = default)
    {
        var user = await users.GetByEmailAsync(User.NormalizeEmail(command.Email), ct);
        if (user is null || !passwordHasher.Verify(user.PasswordHash, command.Password))
            throw new UnauthorizedException(InvalidCredentials);

        return CreateResult(user);
    }

    public async Task<UserDto> GetUserAsync(int userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException("Користувача не знайдено.");
        return UserMapper.ToDto(user);
    }

    public async Task<UserDto> UpdateProfileAsync(int userId, UpdateProfileCommand command, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException("Користувача не знайдено.");

        user.UpdateContacts(command.FullName, command.Phone);
        user.CustomerProfile?.UpdateDeliveryAddress(command.DeliveryCity, command.DeliveryAddress);

        await users.SaveChangesAsync(ct);
        return UserMapper.ToDto(user);
    }

    private AuthResultDto CreateResult(User user)
    {
        var token = tokens.CreateToken(user);
        return new AuthResultDto(token.Token, token.ExpiresAt, UserMapper.ToDto(user));
    }
}
