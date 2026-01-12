using Microsoft.EntityFrameworkCore;
using Supplements.Data;
using Supplements.Interface;
using Supplements.Models;

namespace Supplements.Repository
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly SupplementsContext _context;

        public CategoryRepository(SupplementsContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Categories category)
        {
            await _context.Categories.AddAsync(category);
        }

        public Task DeleteAsync(Categories category)
        {
            _context.Categories.Remove(category);
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<Categories>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Categories?> GetByIdAsync(int id)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync()>0;
        }

        public Task UpdateAsync(Categories category)
        {
             _context.Categories.Update(category);
            return Task.CompletedTask;
        }
    }
}
