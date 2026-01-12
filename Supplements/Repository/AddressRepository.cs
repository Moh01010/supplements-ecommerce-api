using Microsoft.EntityFrameworkCore;
using Supplements.Data;
using Supplements.Interface;
using Supplements.Models;

namespace Supplements.Repository
{
    public class AddressRepository : IAddressRepository
    {
        private readonly SupplementsContext _context;

        public AddressRepository(SupplementsContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Addresses address)
        {
            await _context.addresses.AddAsync(address);
        }

        public Task DeleteAsync(Addresses address)
        {
            _context.addresses.Remove(address);
            return Task.CompletedTask;
        }

        public async Task<Addresses?> GetByIdAsync(int id, string userId)
        {
            return await _context.addresses.FirstOrDefaultAsync(a=>a.Id == id && a.UserId == userId);
        }

        public async Task<IEnumerable<Addresses>> GetUserAddressesAsync(string userId)
        {
            return await _context.addresses.Where(a=>a.UserId==userId).ToListAsync();
        }
        public async Task RemoveDefaultFromOtherAddressesAsync(string userId)
        {
            var addresses = await _context.addresses
                .Where(a => a.UserId == userId && a.IsDefault)
                .ToListAsync();

            foreach (var address in addresses)
            {
                address.IsDefault = false;
            }
        }
        public async Task<bool> AddressBelongsToUserAsync(int addressId, string userId)
        {
            return await _context.addresses
                .AnyAsync(a => a.Id == addressId && a.UserId == userId);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
