using Pharmacy.Domain.Users;

namespace Pharmacy.Application.Auth;

public record RegisterCommand(string Email, string Password, string FullName, string? Phone);

public record LoginCommand(string Email, string Password);

public record UpdateProfileCommand(string FullName, string? Phone, string? DeliveryCity, string? DeliveryAddress);

public record UserDto(
    int Id,
    string Email,
    string FullName,
    string? Phone,
    UserRole Role,
    int? PharmacyId,
    string? DeliveryCity,
    string? DeliveryAddress);

public record AuthResultDto(string Token, DateTime ExpiresAt, UserDto User);
