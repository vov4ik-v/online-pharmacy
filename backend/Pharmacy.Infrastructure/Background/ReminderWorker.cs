using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pharmacy.Application.Reminders;

namespace Pharmacy.Infrastructure.Background;

public class ReminderWorker(
    IServiceScopeFactory scopes,
    IConfiguration configuration,
    ILogger<ReminderWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromSeconds(Math.Max(10, configuration.GetValue("Reminders:CheckIntervalSeconds", 60)));
        logger.LogInformation("Перевірка нагадувань кожні {Seconds} с", interval.TotalSeconds);

        using var timer = new PeriodicTimer(interval);
        do
        {
            try
            {
                using var scope = scopes.CreateScope();
                await scope.ServiceProvider.GetRequiredService<IReminderProcessor>().ProcessDueAsync(stoppingToken);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                logger.LogError(e, "Помилка під час надсилання нагадувань");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
