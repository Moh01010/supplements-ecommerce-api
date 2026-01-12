using Supplements.Models;

namespace Supplements.Interface
{
    public interface IAddressRepository
    {
        Task<IEnumerable<Addresses>> GetUserAddressesAsync(string userId);
        Task<Addresses?> GetByIdAsync(int id, string userId);
        Task AddAsync(Addresses address);
        Task DeleteAsync(Addresses address);
        Task RemoveDefaultFromOtherAddressesAsync(string userId);
        Task<bool> AddressBelongsToUserAsync(int addressId, string userId);
        Task<bool> SaveChangesAsync();
    }
}
