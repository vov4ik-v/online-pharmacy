using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Application.Prescriptions;

public record PrescriptionDto(
    int Id,
    string Number,
    string DoctorName,
    string? Note,
    DateOnly IssuedOn,
    DateOnly ValidUntil,
    PrescriptionStatus Status,
    string? ReviewComment,
    bool IsValidToday,
    bool IsUsed,
    DateTime CreatedAt);

public record CreatePrescriptionCommand(string Number, string DoctorName, DateOnly IssuedOn, DateOnly ValidUntil, string? Note);

public interface IPrescriptionService
{
    Task<IReadOnlyList<PrescriptionDto>> GetMineAsync(int userId, CancellationToken ct = default);
    Task<PrescriptionDto> CreateAsync(int userId, CreatePrescriptionCommand command, CancellationToken ct = default);
    Task DeleteAsync(int userId, int id, CancellationToken ct = default);
}

public class PrescriptionService(IPrescriptionRepository prescriptions, TimeProvider clock) : IPrescriptionService
{
    public async Task<IReadOnlyList<PrescriptionDto>> GetMineAsync(int userId, CancellationToken ct = default)
    {
        var list = await prescriptions.GetByUserAsync(userId, ct);
        var result = new List<PrescriptionDto>(list.Count);
        foreach (var p in list) result.Add(ToDto(p, await prescriptions.IsUsedInOrdersAsync(p.Id, ct)));
        return result;
    }

    public async Task<PrescriptionDto> CreateAsync(int userId, CreatePrescriptionCommand command, CancellationToken ct = default)
    {
        var existing = await prescriptions.GetByUserAsync(userId, ct);
        if (existing.Any(p => string.Equals(p.Number, command.Number.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new ConflictException($"Рецепт №{command.Number.Trim()} вже збережено.");

        Prescription prescription;
        try
        {
            prescription = Prescription.Create(userId, command.Number, command.DoctorName, command.IssuedOn, command.ValidUntil, command.Note);
        }
        catch (DomainException e)
        {
            throw new BusinessRuleException(e.Message);
        }

        await prescriptions.AddAsync(prescription, ct);
        await prescriptions.SaveChangesAsync(ct);
        return ToDto(prescription, false);
    }

    public async Task DeleteAsync(int userId, int id, CancellationToken ct = default)
    {
        var prescription = await prescriptions.GetByIdAsync(id, ct);
        if (prescription is null || prescription.UserId != userId) throw new NotFoundException("Рецепт не знайдено.");
        if (await prescriptions.IsUsedInOrdersAsync(id, ct))
            throw new ConflictException("Рецепт уже використано в замовленні, його не можна видалити.");

        prescriptions.Remove(prescription);
        await prescriptions.SaveChangesAsync(ct);
    }

    private PrescriptionDto ToDto(Prescription p, bool used) => new(
        p.Id, p.Number, p.DoctorName, p.Note, p.IssuedOn, p.ValidUntil, p.Status, p.ReviewComment,
        p.IsValidOn(DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)), used, p.CreatedAt);
}
