namespace Pharmacy.Domain.Common;

/// <summary>Базовий клас для всіх сутностей, що зберігаються в БД.</summary>
public abstract class Entity
{
    public int Id { get; set; }
}
