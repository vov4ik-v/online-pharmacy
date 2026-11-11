namespace Pharmacy.Application.Notifications.Senders;

public abstract class NotificationSenderFactory
{
    public abstract NotificationChannel Channel { get; }

    public abstract bool Supports(NotificationMessage message);

    protected abstract INotificationSender CreateSender();

    public async Task SendAsync(NotificationMessage message, CancellationToken ct = default)
    {
        if (!Supports(message)) return;
        var sender = CreateSender();
        await sender.SendAsync(message, ct);
    }
}
