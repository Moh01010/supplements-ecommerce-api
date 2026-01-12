using Supplements.Models;
namespace Supplements.Interface
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Categories>> GetAllAsync();
        Task<Categories?> GetByIdAsync(int id);
        Task AddAsync(Categories category);
        Task DeleteAsync(Categories category);
        Task UpdateAsync(Categories category);
        Task<bool> SaveChangesAsync();
    }
}
