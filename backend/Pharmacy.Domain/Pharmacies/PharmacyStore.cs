using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Pharmacies;

/// <summary>Аптека мережі: фізична точка для самовивозу та джерело залишків.</summary>
public class PharmacyStore : Entity
{
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string OpeningHours { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public List<Stock> Stocks { get; set; } = [];
}
