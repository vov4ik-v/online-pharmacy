using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Loyalty.Factories;

public interface ILoyaltyPolicyFactoryProvider
{
    IReadOnlyCollection<ILoyaltyPolicyFactory> All { get; }

    ILoyaltyPolicyFactory GetFactory(CustomerCategory category);
}

public class LoyaltyPolicyFactoryProvider : ILoyaltyPolicyFactoryProvider
{
    private readonly IReadOnlyDictionary<CustomerCategory, ILoyaltyPolicyFactory> _factories;

    public LoyaltyPolicyFactoryProvider(IEnumerable<ILoyaltyPolicyFactory> factories)
    {
        _factories = factories.ToDictionary(f => f.Category);

        var missing = Enum.GetValues<CustomerCategory>().Where(c => !_factories.ContainsKey(c)).ToList();
        if (missing.Count > 0)
            throw new InvalidOperationException($"Не зареєстровано фабрику політик для категорій: {string.Join(", ", missing)}.");
    }

    public IReadOnlyCollection<ILoyaltyPolicyFactory> All => _factories.Values.ToList();

    public ILoyaltyPolicyFactory GetFactory(CustomerCategory category) => _factories[category];
}
