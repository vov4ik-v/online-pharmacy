using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Reminders;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Api.Contracts;

public class ReminderRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(MedicationReminder.MinIntervalDays, MedicationReminder.MaxIntervalDays)]
    public int IntervalDays { get; init; } = 30;

    [Required]
    public DateTime? NextRemindAt { get; init; }

    [StringLength(300)]
    public string? Note { get; init; }

    public ReminderCommand ToCommand() => new(ProductId, IntervalDays, NextRemindAt!.Value.ToUniversalTime(), Note);
}

public class ReminderActiveRequest
{
    [Required]
    public bool? Active { get; init; }
}
