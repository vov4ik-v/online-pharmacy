namespace Pharmacy.Domain.Catalog;

public class Medicine : Product
{
    public string ActiveIngredient { get; set; } = string.Empty;
    public string DosageForm { get; set; } = string.Empty;
    public string Strength { get; set; } = string.Empty;

    public override ProductType Type => ProductType.Medicine;

    public void SetPrescriptionRequired(bool required) => RequiresPrescription = required;
}
