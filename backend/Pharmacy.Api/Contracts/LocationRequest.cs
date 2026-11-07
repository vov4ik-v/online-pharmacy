using System.ComponentModel.DataAnnotations;
using Pharmacy.Domain.Common;

namespace Pharmacy.Api.Contracts;

public class LocationRequest : IValidatableObject
{
    [Range(-90, 90)]
    public double? Lat { get; init; }

    [Range(-180, 180)]
    public double? Lng { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Lat.HasValue != Lng.HasValue)
            yield return new ValidationResult("Координати потрібно передавати разом: lat і lng.", [nameof(Lat), nameof(Lng)]);
    }

    public GeoPoint? ToGeoPoint() => Lat is { } lat && Lng is { } lng ? new GeoPoint(lat, lng) : null;
}
