using Supplements.Models;

namespace Supplements.Interface
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Reviews>> GetByProductIdAsync(int productId);
        Task<Reviews?> GetUserReviewAsync(string userId,int productId);
        Task<double> GetAverageRatingAsync(int productId);
        Task<Reviews?> GetByIdAsync(int reviewId);
        Task AddAsync(Reviews review);
        Task DeleteAsync(Reviews reviews);
        Task<bool> SaveChangesAsync();
    }
}
