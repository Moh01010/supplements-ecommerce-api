using Microsoft.EntityFrameworkCore;
using Supplements.Data;
using Supplements.Interface;
using Supplements.Models;

namespace Supplements.Repository
{
    public class ProductSearchRepository: IProductSearchRepository
    {
        private readonly SupplementsContext _context;

        public ProductSearchRepository(SupplementsContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Products>> SearchAsync(string query)
        {
            query=query.ToLower();

            return await _context.Products.Include(p=>p.Categories).Where(p=>
                p.Name.ToLower().Contains(query)||
                p.Description.ToLower().Contains(query)||
                p.Brand.ToLower().Contains(query)).ToListAsync();
        }
    }
}
