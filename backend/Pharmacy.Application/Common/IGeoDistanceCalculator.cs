using Pharmacy.Domain.Common;

namespace Pharmacy.Application.Common;

public interface IGeoDistanceCalculator
{
    double DistanceInKilometers(GeoPoint from, GeoPoint to);
}
