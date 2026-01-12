using Microsoft.EntityFrameworkCore;
using Supplements.Data;
using Supplements.Interface;
using Supplements.Models;

namespace Supplements.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly SupplementsContext _context;

        public OrderRepository(SupplementsContext context)
        {
            _context = context;
        }

        public async Task AddItemAsync(OrderItems items)
        {
            await _context.OrderItems.AddAsync(items);
        }

        public async Task<Orders> GetOrCreateCartAsync(string userId)
        {
            var cart=await _context.Orders
                .Include(o=>o.Items)
                .ThenInclude(i=>i.Products)
                .FirstOrDefaultAsync(o=>o.UserId == userId&&o.Status== "Pending");
            if(cart == null)
            {
                cart = new Orders
                {
                    UserId = userId,
                    Status = "Pending",
                    CreatedAt = DateTime.Now,
                    TotalPrice = 0,
                    PaymentMethod = "None"
                };
                await _context.AddAsync(cart);
                await _context.SaveChangesAsync();
            }
            return cart;
        }

        public async Task<Orders?> GetOrderByIdAsync(int orderId, string userId)
        {
            return await _context.Orders
                .Include(o=>o.Items)
                .ThenInclude(i=>i.Products)
                .FirstOrDefaultAsync(o=>o.Id == orderId&&o.UserId== userId);
        }

        public async Task<IEnumerable<Orders>> GetUserOrdersAsync(string userId)
        {
            return await _context.Orders
                .Include(o=>o.Items)
                .ThenInclude(i=>i.Products)
                .Where(o=>o.UserId == userId&&o.Status!= "Pending").ToListAsync();
        }

        public async Task<bool> HasUserPurchasedProductAsync(string userId, int productId)
        {
            return await _context.Orders
        .Include(o => o.Items)
        .AnyAsync(o =>
            o.UserId == userId &&
            o.Status == "Paid" &&
            o.Items.Any(i => i.ProductId == productId));
        }

        public Task RemoveItemAsync(OrderItems items)
        {
            _context.OrderItems.Remove(items);
            return Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
