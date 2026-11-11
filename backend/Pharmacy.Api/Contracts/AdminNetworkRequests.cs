using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Admin.Network;

namespace Pharmacy.Api.Contracts;

public class SavePharmacyRequest
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(80)]
    public string City { get; init; } = string.Empty;

    [Required, StringLength(250)]
    public string Address { get; init; } = string.Empty;

    [Required, StringLength(30)]
    public string Phone { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string OpeningHours { get; init; } = string.Empty;

    [Range(-90, 90)]
    public double Latitude { get; init; }

    [Range(-180, 180)]
    public double Longitude { get; init; }

    public SavePharmacyCommand ToCommand() => new(Name, City, Address, Phone, OpeningHours, Latitude, Longitude);
}

public class CreatePharmacistRequest : IValidatableObject
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль має містити від 8 до 100 символів.")]
    public string Password { get; init; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; init; } = string.Empty;

    [Phone(ErrorMessage = "Невірний формат телефону."), StringLength(30)]
    public string? Phone { get; init; }

    [Range(1, int.MaxValue)]
    public int PharmacyId { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Password.Any(char.IsLetter) || !Password.Any(char.IsDigit))
            yield return new ValidationResult("Пароль має містити щонайменше одну літеру й одну цифру.", [nameof(Password)]);
    }

    public CreatePharmacistCommand ToCommand() => new(Email, Password, FullName, Phone, PharmacyId);
}

public class UpdatePharmacistRequest
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; init; } = string.Empty;

    [Phone(ErrorMessage = "Невірний формат телефону."), StringLength(30)]
    public string? Phone { get; init; }

    [Range(1, int.MaxValue)]
    public int PharmacyId { get; init; }

    public UpdatePharmacistCommand ToCommand() => new(FullName, Phone, PharmacyId);
}
