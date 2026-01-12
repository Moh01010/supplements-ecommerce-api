
using Microsoft.EntityFrameworkCore;
using Supplements.Data;
using Supplements.Interface;
using Supplements.Models;

namespace Supplements.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly SupplementsContext _context;

        public ProductRepository(SupplementsContext context)
        {
            _context = context;
        }

        public async Task AddAcync(Products products)
        {
            await _context.Products.AddAsync(products);
        }

        public Task DeleteAcync(Products products)
        {
            _context.Products.Remove(products);
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<Products>> GetAllAsync()
        {
            return await _context.Products.Include(p => p.Categories).ToListAsync();
        }

        public async Task<Products?> GetByIdAsync(int id)
        {
            return await _context.Products.Include(p=>p.Categories).FirstOrDefaultAsync(p=>p.Id==id);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public Task UpdateAcync(Products products)
        {
            _context.Products.Update(products);
            return Task.CompletedTask;
        }
    }
}
