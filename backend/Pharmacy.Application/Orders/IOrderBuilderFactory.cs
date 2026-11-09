namespace Pharmacy.Application.Orders;

public interface IOrderBuilderFactory
{
    OrderBuilder Create();
}

public class OrderBuilderFactory(IOrderNumberGenerator numbers) : IOrderBuilderFactory
{
    public OrderBuilder Create() => new(numbers);
}
