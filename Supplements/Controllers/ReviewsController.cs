using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Supplements.Dtos;
using Supplements.Interface;
using Supplements.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Supplements.Controllers
{
    [Route("api/products/{productId}/reviews")]
    [ApiController]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IReviewRepository _reviewRepo;
        private readonly IOrderRepository _orderRepo;

        public ReviewsController(IReviewRepository reviewRepository, IReviewRepository reviewRepo, IOrderRepository orderRepo)
        {
            _reviewRepository = reviewRepository;
            _reviewRepo = reviewRepo;
            _orderRepo = orderRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetReviews(int productId)
        {
            var reviews=await _reviewRepository.GetByProductIdAsync(productId);
            var response = reviews.Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                UserName = r.ApplicationUser.UserName,
                CreatedAt = r.CreatedAt
            });
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> AddReview(int productId, CreateReviewDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var hasPurchased =
                await _orderRepo.HasUserPurchasedProductAsync(userId, productId);

            if (!hasPurchased)
                return BadRequest(
                    "You must purchase this product before reviewing it");

            var existing =
                await _reviewRepo.GetUserReviewAsync(userId, productId);

            if (existing != null)
                return BadRequest(
                    "You already reviewed this product");

            var review = new Reviews
            {
                ProductId = productId,
                UserId = userId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepo.AddAsync(review);
            await _reviewRepo.SaveChangesAsync();

            return Ok("Review added successfully");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteReview(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var review=await _reviewRepository.GetUserReviewAsync(userId,productId);
            if(review == null)
                return NotFound();
            await _reviewRepository.DeleteAsync(review);
            await _reviewRepository.SaveChangesAsync();
            return Ok("Review deleted");
        }
        [HttpGet("average")]
        public async Task<IActionResult> GetAverageRating(int productId)
        {
            var avg = await _reviewRepository.GetAverageRatingAsync(productId);
            return Ok(new { averageRating = avg });
        }
        [HttpPut]
        public async Task<IActionResult> UpdateReview(int productId,UpdateReviewDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var review = await _reviewRepository.GetUserReviewAsync(userId, productId);
            if (review == null)
                return NotFound("Review not found");

            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            review.CreatedAt = DateTime.UtcNow;

            await _reviewRepository.SaveChangesAsync();

            return Ok("Review updated");
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("admin/{reviewId}")]
        public async Task<IActionResult> AdminDeleteReview(int reviewId)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
                return NotFound();

            await _reviewRepository.DeleteAsync(review);
            await _reviewRepository.SaveChangesAsync();

            return Ok("Review deleted by admin ");
        }
    }
}
