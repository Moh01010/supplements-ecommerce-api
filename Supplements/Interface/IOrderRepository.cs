using Supplements.Models;

namespace Supplements.Interface
{
    public interface IOrderRepository
    {
        Task<Orders> GetOrCreateCartAsync(string userId);
        Task<Orders?> GetOrderByIdAsync(int orderId, string userId);
        Task<IEnumerable<Orders>> GetUserOrdersAsync(string userId);
        Task AddItemAsync(OrderItems items);
        Task RemoveItemAsync(OrderItems items);
        Task<bool> HasUserPurchasedProductAsync(string userId, int productId);
        Task<bool> SaveChangesAsync();
    }
}
