using Microsoft.AspNetCore.Identity;
using Pharmacy.Application.Auth;

namespace Pharmacy.Infrastructure.Auth;

public class IdentityPasswordHasherAdapter : IPasswordHasher
{
    private static readonly object AnyUser = new();
    private readonly PasswordHasher<object> _inner = new();

    public string Hash(string password) => _inner.HashPassword(AnyUser, password);

    public bool Verify(string passwordHash, string password) =>
        _inner.VerifyHashedPassword(AnyUser, passwordHash, password) != PasswordVerificationResult.Failed;
}
