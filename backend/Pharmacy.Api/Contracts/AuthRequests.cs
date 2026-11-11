using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Auth;

namespace Pharmacy.Api.Contracts;

public class RegisterRequest : IValidatableObject
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль має містити від 8 до 100 символів.")]
    public string Password { get; init; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; init; } = string.Empty;

    [Phone(ErrorMessage = "Невірний формат телефону."), StringLength(30)]
    public string? Phone { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Password.Any(char.IsLetter) || !Password.Any(char.IsDigit))
            yield return new ValidationResult("Пароль має містити щонайменше одну літеру й одну цифру.", [nameof(Password)]);
    }

    public RegisterCommand ToCommand() => new(Email, Password, FullName, Phone);
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;

    public LoginCommand ToCommand() => new(Email, Password);
}

public class UpdateProfileRequest
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; init; } = string.Empty;

    [Phone(ErrorMessage = "Невірний формат телефону."), StringLength(30)]
    public string? Phone { get; init; }

    [StringLength(80)]
    public string? DeliveryCity { get; init; }

    [StringLength(250)]
    public string? DeliveryAddress { get; init; }

    public UpdateProfileCommand ToCommand() => new(FullName, Phone, DeliveryCity, DeliveryAddress);
}
