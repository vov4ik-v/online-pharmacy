namespace Pharmacy.Domain.Catalog;

/// <summary>Медичний виріб: тонометри, термометри, перев'язувальні матеріали тощо.</summary>
public class MedicalDevice : Product
{
    public string Purpose { get; set; } = string.Empty;
    public int? WarrantyMonths { get; set; }

    public override ProductType Type => ProductType.MedicalDevice;
}
