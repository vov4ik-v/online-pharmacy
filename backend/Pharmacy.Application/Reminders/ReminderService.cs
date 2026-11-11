using Pharmacy.Application.Catalog;
using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Reminders;

public record ReminderDto(
    int Id,
    int ProductId,
    string ProductName,
    int IntervalDays,
    string? Note,
    DateTime NextRemindAt,
    DateTime? LastSentAt,
    bool IsActive);

public record ReminderCommand(int ProductId, int IntervalDays, DateTime NextRemindAt, string? Note);

public interface IReminderService
{
    Task<IReadOnlyList<ReminderDto>> GetMineAsync(int userId, CancellationToken ct = default);
    Task<ReminderDto> CreateAsync(int userId, ReminderCommand command, CancellationToken ct = default);
    Task<ReminderDto> UpdateAsync(int userId, int id, ReminderCommand command, CancellationToken ct = default);
    Task<ReminderDto> SetActiveAsync(int userId, int id, bool active, CancellationToken ct = default);
    Task DeleteAsync(int userId, int id, CancellationToken ct = default);
}

public class ReminderService(
    IReminderRepository reminders,
    ICatalogRepository catalog,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IReminderService
{
    public async Task<IReadOnlyList<ReminderDto>> GetMineAsync(int userId, CancellationToken ct = default) =>
        (await reminders.GetForUserAsync(userId, ct)).Select(v => ToDto(v.Reminder, v.ProductName)).ToList();

    public async Task<ReminderDto> CreateAsync(int userId, ReminderCommand command, CancellationToken ct = default)
    {
        var product = await catalog.GetProductWithDetailsAsync(command.ProductId, ct)
            ?? throw new NotFoundException($"Товар з id {command.ProductId} не знайдено.");
        if (await reminders.ExistsAsync(userId, command.ProductId, ct))
            throw new ConflictException("Нагадування для цього препарату вже існує.");

        var reminder = MedicationReminder.Create(userId, command.ProductId, command.IntervalDays, Utc(command.NextRemindAt), command.Note);
        await reminders.AddAsync(reminder, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(reminder, product.Name);
    }

    public async Task<ReminderDto> UpdateAsync(int userId, int id, ReminderCommand command, CancellationToken ct = default)
    {
        var reminder = await GetOwnAsync(userId, id, ct);
        reminder.Update(command.IntervalDays, Utc(command.NextRemindAt), command.Note);
        await unitOfWork.SaveChangesAsync(ct);
        return await ReloadAsync(userId, reminder.Id, ct);
    }

    public async Task<ReminderDto> SetActiveAsync(int userId, int id, bool active, CancellationToken ct = default)
    {
        var reminder = await GetOwnAsync(userId, id, ct);
        if (active) reminder.Resume(clock.GetUtcNow().UtcDateTime);
        else reminder.Pause();
        await unitOfWork.SaveChangesAsync(ct);
        return await ReloadAsync(userId, reminder.Id, ct);
    }

    public async Task DeleteAsync(int userId, int id, CancellationToken ct = default)
    {
        reminders.Remove(await GetOwnAsync(userId, id, ct));
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<MedicationReminder> GetOwnAsync(int userId, int id, CancellationToken ct) =>
        await reminders.GetAsync(userId, id, ct) ?? throw new NotFoundException("Нагадування не знайдено.");

    private async Task<ReminderDto> ReloadAsync(int userId, int id, CancellationToken ct)
    {
        var view = (await reminders.GetForUserAsync(userId, ct)).First(v => v.Reminder.Id == id);
        return ToDto(view.Reminder, view.ProductName);
    }

    private static DateTime Utc(DateTime value) =>
        value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);

    private static ReminderDto ToDto(MedicationReminder r, string productName) =>
        new(r.Id, r.ProductId, productName, r.IntervalDays, r.Note, r.NextRemindAt, r.LastSentAt, r.IsActive);
}
