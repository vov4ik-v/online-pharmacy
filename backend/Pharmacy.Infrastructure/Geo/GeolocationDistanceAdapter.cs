using Geolocation;
using Pharmacy.Application.Common;
using Pharmacy.Domain.Common;

namespace Pharmacy.Infrastructure.Geo;

public class GeolocationDistanceAdapter : IGeoDistanceCalculator
{
    private const int Precision = 3;

    public double DistanceInKilometers(GeoPoint from, GeoPoint to)
    {
        var origin = new Coordinate(from.Latitude, from.Longitude);
        var destination = new Coordinate(to.Latitude, to.Longitude);
        return GeoCalculator.GetDistance(origin, destination, Precision, DistanceUnit.Kilometers);
    }
}
