namespace Pharmacy.Domain.Catalog;

public class Vitamin : Product
{
    public string Composition { get; set; } = string.Empty;
    public string DosageForm { get; set; } = string.Empty;

    public override ProductType Type => ProductType.Vitamin;
}
