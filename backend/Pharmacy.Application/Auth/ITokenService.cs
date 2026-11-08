using Pharmacy.Domain.Users;

namespace Pharmacy.Application.Auth;

public interface ITokenService
{
    AccessToken CreateToken(User user);
}

public record AccessToken(string Token, DateTime ExpiresAt);
