using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders;

public record StaffActor(int UserId, int? PharmacyId, bool IsAdmin)
{
    public bool IsPharmacist => !IsAdmin && PharmacyId is not null;
}

public static class OrderAccessPolicy
{
    public static bool CanManage(StaffActor actor, Order order) =>
        actor.IsAdmin ||
        (actor.IsPharmacist &&
         order.Delivery.Method == DeliveryMethod.Pickup &&
         order.Delivery.PharmacyId == actor.PharmacyId);

    public static void EnsureCanManage(StaffActor actor, Order order)
    {
        if (!CanManage(actor, order)) throw new NotFoundException("Замовлення не знайдено.");
    }

    public static StaffOrderFilter Restrict(StaffActor actor, StaffOrderFilter filter)
    {
        if (actor.IsAdmin) return filter;
        if (!actor.IsPharmacist) throw new UnauthorizedException("Немає доступу до замовлень.");
        return filter with { PharmacyId = actor.PharmacyId, DeliveryMethod = DeliveryMethod.Pickup };
    }
}
