using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Api.Contracts;

public class SubscribeRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(1, int.MaxValue)]
    public int? PharmacyId { get; init; }
}
