using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Catalog;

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

    public IEnumerable<int> GetSubtreeIds() =>
        Children.SelectMany(c => c.GetSubtreeIds()).Prepend(Id);
}
