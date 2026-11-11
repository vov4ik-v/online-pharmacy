using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Events;
using Pharmacy.Application.Pricing;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Promotions;

namespace Pharmacy.Application.Admin.Marketing;

public record PromotionDto(
    int Id,
    string Title,
    string? Description,
    decimal DiscountPercent,
    int? ProductId,
    int? CategoryId,
    DateTime StartsAt,
    DateTime EndsAt,
    bool IsEnabled,
    bool IsActiveNow);

public record SavePromotionCommand(
    string Title,
    string? Description,
    decimal DiscountPercent,
    int? ProductId,
    int? CategoryId,
    DateTime StartsAt,
    DateTime EndsAt);

public interface IAdminPromotionService
{
    Task<IReadOnlyList<PromotionDto>> GetAllAsync(CancellationToken ct = default);
    Task<PromotionDto> CreateAsync(SavePromotionCommand command, CancellationToken ct = default);
    Task<PromotionDto> UpdateAsync(int id, SavePromotionCommand command, CancellationToken ct = default);
    Task<PromotionDto> SetEnabledAsync(int id, bool enabled, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public class AdminPromotionService(
    IPromotionRepository promotions,
    IDomainEventPublisher events,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IAdminPromotionService
{
    public async Task<IReadOnlyList<PromotionDto>> GetAllAsync(CancellationToken ct = default) =>
        (await promotions.GetAllAsync(ct)).Select(ToDto).ToList();

    public async Task<PromotionDto> CreateAsync(SavePromotionCommand c, CancellationToken ct = default)
    {
        var promotion = Wrap(() => Promotion.Create(
            c.Title, c.Description, c.DiscountPercent, c.ProductId, c.CategoryId, Utc(c.StartsAt), Utc(c.EndsAt)));
        await promotions.AddAsync(promotion, ct);
        await unitOfWork.SaveChangesAsync(ct);
        await AnnounceIfActiveAsync(promotion, ct);
        return ToDto(promotion);
    }

    public async Task<PromotionDto> UpdateAsync(int id, SavePromotionCommand c, CancellationToken ct = default)
    {
        var promotion = await GetAsync(id, ct);
        Wrap(() =>
        {
            promotion.Update(c.Title, c.Description, c.DiscountPercent, c.ProductId, c.CategoryId, Utc(c.StartsAt), Utc(c.EndsAt));
            return promotion;
        });
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(promotion);
    }

    public async Task<PromotionDto> SetEnabledAsync(int id, bool enabled, CancellationToken ct = default)
    {
        var promotion = await GetAsync(id, ct);
        var wasActive = promotion.IsActiveAt(Now);
        promotion.SetEnabled(enabled);
        await unitOfWork.SaveChangesAsync(ct);
        if (!wasActive) await AnnounceIfActiveAsync(promotion, ct);
        return ToDto(promotion);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        promotions.Remove(await GetAsync(id, ct));
        await unitOfWork.SaveChangesAsync(ct);
    }

    private DateTime Now => clock.GetUtcNow().UtcDateTime;

    private async Task AnnounceIfActiveAsync(Promotion p, CancellationToken ct)
    {
        if (p.IsActiveAt(Now))
            await events.PublishAsync(new PromotionStartedEvent(p.Id, p.Title, p.Description, p.DiscountPercent, p.EndsAt), ct);
    }

    private async Task<Promotion> GetAsync(int id, CancellationToken ct) =>
        await promotions.GetAsync(id, ct) ?? throw new NotFoundException("Акцію не знайдено.");

    private PromotionDto ToDto(Promotion p) => new(
        p.Id, p.Title, p.Description, p.DiscountPercent, p.ProductId, p.CategoryId, p.StartsAt, p.EndsAt, p.IsEnabled, p.IsActiveAt(Now));

    private static T Wrap<T>(Func<T> action)
    {
        try
        {
            return action();
        }
        catch (DomainException e)
        {
            throw new BusinessRuleException(e.Message);
        }
    }

    private static DateTime Utc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
