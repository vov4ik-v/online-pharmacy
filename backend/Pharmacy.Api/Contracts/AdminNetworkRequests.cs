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
