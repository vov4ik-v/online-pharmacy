namespace Pharmacy.Domain.Catalog;

public interface ICatalogComponent
{
    string Name { get; }

    int CountProducts();

    IEnumerable<Product> GetProducts();
}
