namespace Pharmacy.Domain.Catalog;

public class MedicalDevice : Product
{
    public string Purpose { get; set; } = string.Empty;
    public int? WarrantyMonths { get; set; }

    public override ProductType Type => ProductType.MedicalDevice;
}
