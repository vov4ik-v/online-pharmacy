using Pharmacy.Application.Catalog;
using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Subscriptions;

public record SubscriptionDto(int Id, int ProductId, string ProductName, int? PharmacyId, string? PharmacyName, DateTime CreatedAt);

public interface ISubscriptionService
{
    Task<IReadOnlyList<SubscriptionDto>> GetMineAsync(int userId, CancellationToken ct = default);
    Task<SubscriptionDto> SubscribeAsync(int userId, int productId, int? pharmacyId, CancellationToken ct = default);
    Task UnsubscribeAsync(int userId, int id, CancellationToken ct = default);
}

public class SubscriptionService(
    ISubscriptionRepository subscriptions,
    ICatalogRepository catalog,
    IPharmacyRepository pharmacies,
    IUnitOfWork unitOfWork) : ISubscriptionService
{
    public async Task<IReadOnlyList<SubscriptionDto>> GetMineAsync(int userId, CancellationToken ct = default) =>
        (await subscriptions.GetActiveForUserAsync(userId, ct))
            .Select(v => ToDto(v.Subscription, v.ProductName, v.PharmacyName))
            .ToList();

    public async Task<SubscriptionDto> SubscribeAsync(int userId, int productId, int? pharmacyId, CancellationToken ct = default)
    {
        var product = await catalog.GetProductWithDetailsAsync(productId, ct)
            ?? throw new NotFoundException($"Товар з id {productId} не знайдено.");

        string? pharmacyName = null;
        if (pharmacyId is { } id)
        {
            var pharmacy = await pharmacies.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Аптеку з id {id} не знайдено.");
            pharmacyName = pharmacy.Name;
        }

        var existing = await subscriptions.FindActiveAsync(userId, productId, pharmacyId, ct);
        if (existing is not null) return ToDto(existing, product.Name, pharmacyName);

        var available = product.Stocks
            .Where(s => pharmacyId is null || s.PharmacyId == pharmacyId)
            .Sum(s => Math.Max(s.Available, 0));
        if (available > 0)
            throw new BusinessRuleException(pharmacyId is null
                ? "Товар уже є в наявності, його можна замовити зараз."
                : "Товар уже є в цій аптеці, його можна замовити зараз.");

        var subscription = AvailabilitySubscription.Create(userId, productId, pharmacyId);
        await subscriptions.AddAsync(subscription, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(subscription, product.Name, pharmacyName);
    }

    public async Task UnsubscribeAsync(int userId, int id, CancellationToken ct = default)
    {
        var subscription = await subscriptions.GetAsync(userId, id, ct) ?? throw new NotFoundException("Підписку не знайдено.");
        subscriptions.Remove(subscription);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static SubscriptionDto ToDto(AvailabilitySubscription s, string productName, string? pharmacyName) =>
        new(s.Id, s.ProductId, productName, s.PharmacyId, pharmacyName, s.CreatedAt);
}
