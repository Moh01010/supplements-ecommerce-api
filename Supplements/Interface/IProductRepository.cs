using Supplements.Models;
namespace Supplements.Interface
{
    public interface IProductRepository
    {
        Task<IEnumerable<Products>> GetAllAsync();
        Task<Products?> GetByIdAsync(int id);
        Task AddAcync(Products products);
        Task UpdateAcync(Products products);
        Task DeleteAcync(Products products);
        Task<bool> SaveChangesAsync();
    }
}
