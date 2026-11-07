using Pharmacy.Domain.Catalog;

namespace Pharmacy.Tests.Domain;

public class CategoryCompositeTests
{
    private static Medicine Med(string name) => new() { Name = name, Price = 10m };

    [Fact]
    public void Product_is_a_leaf_with_one_item()
    {
        ICatalogComponent product = Med("Парацетамол");

        Assert.Equal(1, product.CountProducts());
        Assert.Single(product.GetProducts());
    }

    [Fact]
    public void Category_counts_products_in_whole_subtree()
    {
        var medicines = new Category { Id = 1, Name = "Ліки" };
        var pain = new Category { Id = 2, Name = "Знеболювальні" };
        var allergy = new Category { Id = 3, Name = "Алергія" };
        medicines.AddChild(pain);
        medicines.AddChild(allergy);

        pain.Products.AddRange([Med("Нурофен"), Med("Аспірин")]);
        allergy.Products.Add(Med("Лоратадин"));

        Assert.Equal(3, medicines.CountProducts());
        Assert.Equal(2, pain.CountProducts());
        Assert.Equal(["Нурофен", "Аспірин", "Лоратадин"], medicines.GetProducts().Select(p => p.Name));
        Assert.Equal([1, 2, 3], medicines.GetSubtreeIds().Order());
    }

    [Fact]
    public void AddChild_sets_parent()
    {
        var root = new Category { Name = "Ліки" };
        var child = new Category { Name = "Діабет" };

        root.AddChild(child);

        Assert.Same(root, child.Parent);
        Assert.True(root.IsRoot);
    }
}
