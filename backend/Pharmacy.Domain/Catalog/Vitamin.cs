namespace Pharmacy.Domain.Catalog;

/// <summary>Вітаміни та дієтичні добавки: завжди безрецептурні.</summary>
public class Vitamin : Product
{
    public string Composition { get; set; } = string.Empty;
    public string DosageForm { get; set; } = string.Empty;

    public override ProductType Type => ProductType.Vitamin;
}
