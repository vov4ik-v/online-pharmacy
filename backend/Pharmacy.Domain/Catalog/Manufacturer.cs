using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Catalog;

public class Manufacturer : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public List<Product> Products { get; set; } = [];
}
