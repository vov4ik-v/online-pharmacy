using System.Globalization;
using Pharmacy.Application.Auth;
using Pharmacy.Application.Events;
using Pharmacy.Application.Notifications.Senders;
using Pharmacy.Domain.Notifications;
using Pharmacy.Domain.Users;

namespace Pharmacy.Application.Notifications.Handlers;

public class PromotionStartedNotificationHandler(IUserRepository users, INotificationDispatcher dispatcher)
    : IDomainEventHandler<PromotionStartedEvent>
{
    private static readonly CultureInfo Ukrainian = CultureInfo.GetCultureInfo("uk-UA");

    public async Task HandleAsync(PromotionStartedEvent e, CancellationToken ct = default)
    {
        var customers = await users.GetAllAsync(UserRole.Customer, ct);
        var text = $"{e.Description ?? $"Знижка {e.DiscountPercent:0.##}%"}. Діє до {e.EndsAt.ToString("d MMMM", Ukrainian)}.";

        foreach (var customer in customers)
            await dispatcher.DispatchAsync(
                new NotificationMessage(customer.Id, NotificationType.Promotion, $"Акція: {e.Title}", text, "/catalog"), ct);
    }
}
