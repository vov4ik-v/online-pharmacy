using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Tests.Domain;

public class StockTests
{
    [Fact]
    public void Reserve_decreases_available_quantity()
    {
        var stock = new Stock { Quantity = 10 };

        stock.Reserve(3);

        Assert.Equal(3, stock.Reserved);
        Assert.Equal(7, stock.Available);
    }

    [Fact]
    public void Cannot_reserve_more_than_available()
    {
        var stock = new Stock { Quantity = 5, Reserved = 4 };

        Assert.False(stock.IsAvailable(2));
        Assert.Throws<InvalidOperationException>(() => stock.Reserve(2));
    }

    [Fact]
    public void Release_returns_items_to_available()
    {
        var stock = new Stock { Quantity = 5, Reserved = 3 };

        stock.ReleaseReservation(3);

        Assert.Equal(5, stock.Available);
    }
}
