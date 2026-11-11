using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Prescriptions;

namespace Pharmacy.Api.Contracts;

public class CreatePrescriptionRequest
{
    [Required, StringLength(50)]
    public string Number { get; init; } = string.Empty;

    [Required, StringLength(150)]
    public string DoctorName { get; init; } = string.Empty;

    [Required]
    public DateOnly? IssuedOn { get; init; }

    [Required]
    public DateOnly? ValidUntil { get; init; }

    [StringLength(500)]
    public string? Note { get; init; }

    public CreatePrescriptionCommand ToCommand() => new(Number, DoctorName, IssuedOn!.Value, ValidUntil!.Value, Note);
}
