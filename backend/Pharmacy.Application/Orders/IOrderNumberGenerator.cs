namespace Pharmacy.Application.Orders;

public interface IOrderNumberGenerator
{
    string Next();
}

public class OrderNumberGenerator(TimeProvider clock) : IOrderNumberGenerator
{
    public string Next() =>
        $"AP-{clock.GetUtcNow():yyMMdd}-{Random.Shared.Next(10000, 100000)}";
}
