namespace Pharmacy.Application.Carts;

public interface ICartService
{
    Task<CartDto> GetCartAsync(int userId, CancellationToken ct = default);
    Task<CartDto> AddItemAsync(int userId, int productId, int quantity, CancellationToken ct = default);
    Task<CartDto> ChangeQuantityAsync(int userId, int productId, int quantity, CancellationToken ct = default);
    Task<CartDto> RemoveItemAsync(int userId, int productId, CancellationToken ct = default);
    Task<CartDto> ClearAsync(int userId, CancellationToken ct = default);
}
