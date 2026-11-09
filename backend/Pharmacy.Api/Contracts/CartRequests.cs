using System.ComponentModel.DataAnnotations;
using Pharmacy.Domain.Carts;

namespace Pharmacy.Api.Contracts;

public class AddCartItemRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(1, Cart.MaxQuantityPerItem)]
    public int Quantity { get; init; } = 1;
}

public class ChangeCartItemRequest
{
    [Range(1, Cart.MaxQuantityPerItem)]
    public int Quantity { get; init; }
}
