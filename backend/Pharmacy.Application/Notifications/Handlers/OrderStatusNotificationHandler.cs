using Pharmacy.Application.Common;
using Pharmacy.Application.Events;
using Pharmacy.Domain.Notifications;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Notifications.Handlers;

public class OrderStatusNotificationHandler(INotificationRepository notifications, IUnitOfWork unitOfWork)
    : IDomainEventHandler<OrderStatusChangedEvent>
{
    public async Task HandleAsync(OrderStatusChangedEvent e, CancellationToken ct = default)
    {
        var (title, message) = Describe(e);
        await notifications.AddAsync(
            Notification.Create(e.CustomerId, NotificationType.OrderStatusChanged, title, message, $"/orders/{e.OrderId}"), ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static (string Title, string Message) Describe(OrderStatusChangedEvent e) => e.To switch
    {
        OrderStatus.New => ($"Замовлення {e.OrderNumber} прийнято", "Ми отримали ваше замовлення і скоро його опрацюємо."),
        OrderStatus.Confirmed => ($"Замовлення {e.OrderNumber} підтверджено", "Замовлення підтверджено, незабаром почнемо його збирати."),
        OrderStatus.Assembling => ($"Замовлення {e.OrderNumber} збирається", "Фармацевт збирає ваше замовлення."),
        OrderStatus.Shipped => ($"Замовлення {e.OrderNumber} в дорозі", "Замовлення передано кур'єру. Він зателефонує перед доставкою."),
        OrderStatus.Delivered => ($"Замовлення {e.OrderNumber} доставлено", "Дякуємо за покупку! Бажаємо здоров'я."),
        OrderStatus.Reserved => ($"Замовлення {e.OrderNumber} заброньовано", "Товари відкладено в аптеці, готуємо замовлення до видачі."),
        OrderStatus.ReadyForPickup => ($"Замовлення {e.OrderNumber} готове до видачі", "Можна забирати в обраній аптеці. Не забудьте рецепт, якщо він потрібен."),
        OrderStatus.Completed => ($"Замовлення {e.OrderNumber} видано", "Дякуємо за покупку! Бажаємо здоров'я."),
        OrderStatus.Cancelled => ($"Замовлення {e.OrderNumber} скасовано",
            string.IsNullOrWhiteSpace(e.Comment) ? "Замовлення скасовано." : $"Причина: {e.Comment}"),
        _ => ($"Замовлення {e.OrderNumber}", "Статус замовлення змінено.")
    };
}
