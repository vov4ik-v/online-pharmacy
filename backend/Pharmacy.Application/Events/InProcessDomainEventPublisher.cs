using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Pharmacy.Application.Events;

public class InProcessDomainEventPublisher(
    IServiceProvider services,
    ILogger<InProcessDomainEventPublisher> logger) : IDomainEventPublisher
{
    public async Task PublishAsync<TEvent>(TEvent domainEvent, CancellationToken ct = default) where TEvent : IDomainEvent
    {
        var handlers = services.GetServices<IDomainEventHandler<TEvent>>().ToList();
        logger.LogInformation("Подія {Event}: підписників {Count}", typeof(TEvent).Name, handlers.Count);

        foreach (var handler in handlers)
        {
            try
            {
                await handler.HandleAsync(domainEvent, ct);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                logger.LogError(e, "Підписник {Handler} не обробив подію {Event}", handler.GetType().Name, typeof(TEvent).Name);
            }
        }
    }
}
