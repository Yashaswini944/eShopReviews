using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicationCore.Contracts.Repositories;
using ApplicationCore.Contracts.Services;
using ApplicationCore.Entities;

namespace Infrastructure.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public Task<IEnumerable<Review>> GetReviewsForProductAsync(int productId)
        {
            return _reviewRepository.GetReviewsByProductAsync(productId);
        }

        public Task<Review> GetReviewAsync(int id)
        {
            return _reviewRepository.GetReviewByIdAsync(id);
        }

        public async Task<int> AddReviewAsync(Review review)
        {
            review.CreatedAt = DateTime.UtcNow;
            return await _reviewRepository.CreateReviewAsync(review);
        }

        public async Task<bool> UpdateReviewAsync(Review review)
        {
            review.UpdatedAt = DateTime.UtcNow;
            return await _reviewRepository.UpdateReviewAsync(review);
        }

        public Task<bool> DeleteReviewAsync(int id)
        {
            return _reviewRepository.DeleteReviewAsync(id);
        }
    }
}
