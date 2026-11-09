using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Application.Orders.Validation;

public class PrescriptionHandler : CheckoutValidationHandler
{
    protected override Task<bool> CheckAsync(CheckoutContext context, CancellationToken ct)
    {
        var rxItems = context.Cart!.Items.Where(i => i.Product!.RequiresPrescription).ToList();
        if (rxItems.Count == 0) return Task.FromResult(true);

        if (context.Delivery.Method == DeliveryMethod.Courier)
            context.AddIssue("prescription.courier",
                "Рецептурні препарати не доставляються кур'єром, оберіть самовивіз з аптеки.");

        var prescription = context.Prescription;
        if (prescription is null || prescription.UserId != context.UserId)
            context.AddIssue("prescription.required",
                $"Для препаратів «{string.Join("», «", rxItems.Select(i => i.Product!.Name))}» потрібен рецепт.");
        else if (prescription.Status == PrescriptionStatus.Rejected)
            context.AddIssue("prescription.rejected", $"Рецепт №{prescription.Number} відхилено: {prescription.ReviewComment}");
        else if (!prescription.IsValidOn(context.Today))
            context.AddIssue("prescription.expired", $"Рецепт №{prescription.Number} недійсний на сьогодні.");

        return Task.FromResult(true);
    }
}
