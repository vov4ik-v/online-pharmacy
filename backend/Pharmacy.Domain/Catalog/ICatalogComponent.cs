namespace Pharmacy.Domain.Catalog;

/// <summary>
/// Composite: спільний інтерфейс для категорії (контейнер) і товару (лист).
/// Дозволяє однаково працювати з окремим товаром і цілою гілкою каталогу.
/// </summary>
public interface ICatalogComponent
{
    string Name { get; }

    /// <summary>Кількість товарів у компоненті (для товару: 1, для категорії: уся гілка).</summary>
    int CountProducts();

    /// <summary>Усі товари компонента, включно з вкладеними підкатегоріями.</summary>
    IEnumerable<Product> GetProducts();
}
