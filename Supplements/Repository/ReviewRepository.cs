using Microsoft.EntityFrameworkCore;
using Supplements.Data;
using Supplements.Interface;
using Supplements.Models;

namespace Supplements.Repository
{
    public class ReviewRepository: IReviewRepository
    {
        private readonly SupplementsContext _context;

        public ReviewRepository(SupplementsContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Reviews review)
        {
            await _context.Reviews.AddAsync(review);
        }

        public Task DeleteAsync(Reviews reviews)
        {
            _context.Reviews.Remove(reviews);
            return Task.CompletedTask;
        }

        public async Task<double> GetAverageRatingAsync(int productId)
        {
            var reviews = await _context.Reviews
        .Where(r => r.ProductId == productId)
        .ToListAsync();

            if (!reviews.Any())
                return 0;

            return Math.Round(reviews.Average(r => r.Rating), 1);
        }

        public async Task<Reviews?> GetByIdAsync(int reviewId)
        {
            return await _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId);
        }

        public async Task<IEnumerable<Reviews>> GetByProductIdAsync(int productId)
        {
            return await _context.Reviews
                .Include(r=>r.ApplicationUser)
                .Where(r=>r.ProductId == productId)
                .OrderByDescending(r=>r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Reviews?> GetUserReviewAsync(string userId, int productId)
        {
            return await _context.Reviews
                .FirstOrDefaultAsync(r=>r.UserId == userId && r.ProductId == productId);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
