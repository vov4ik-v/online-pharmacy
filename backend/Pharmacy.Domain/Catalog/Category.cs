using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Catalog;

/// <summary>
/// Категорія каталогу. Composite: може містити підкатегорії та товари.
/// Приклад дерева: Ліки → Знеболювальні та жарознижувальні → Нурофен.
/// </summary>
public class Category : Entity, ICatalogComponent
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public int? ParentId { get; set; }
    public Category? Parent { get; set; }

    public List<Category> Children { get; set; } = [];
    public List<Product> Products { get; set; } = [];

    public bool IsRoot => ParentId is null;

    public void AddChild(Category child)
    {
        child.Parent = this;
        Children.Add(child);
    }

    public int CountProducts() =>
        Products.Count + Children.Sum(c => c.CountProducts());

    public IEnumerable<Product> GetProducts() =>
        Products.Concat(Children.SelectMany(c => c.GetProducts()));

    /// <summary>Id цієї категорії та всіх вкладених (для фільтра каталогу за гілкою).</summary>
    public IEnumerable<int> GetSubtreeIds() =>
        Children.SelectMany(c => c.GetSubtreeIds()).Prepend(Id);
}
