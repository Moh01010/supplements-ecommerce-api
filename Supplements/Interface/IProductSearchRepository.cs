using Supplements.Models;

namespace Supplements.Interface
{
    public interface IProductSearchRepository
    {
        Task<IEnumerable<Products>> SearchAsync(string query);
    }
}
