using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Delivery;

public interface IDeliveryStrategyResolver
{
    IReadOnlyCollection<IDeliveryStrategy> All { get; }

    IDeliveryStrategy Resolve(DeliveryMethod method);
}

public class DeliveryStrategyResolver(IEnumerable<IDeliveryStrategy> strategies) : IDeliveryStrategyResolver
{
    private readonly IReadOnlyDictionary<DeliveryMethod, IDeliveryStrategy> _strategies =
        strategies.ToDictionary(s => s.Method);

    public IReadOnlyCollection<IDeliveryStrategy> All => _strategies.Values.ToList();

    public IDeliveryStrategy Resolve(DeliveryMethod method) =>
        _strategies.TryGetValue(method, out var strategy)
            ? strategy
            : throw new InvalidOperationException($"Немає стратегії для способу доставки {method}.");
}
