using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicationCore.Entities;

namespace ApplicationCore.Contracts.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetReviewsForProductAsync(int productId);

        Task<Review> GetReviewAsync(int id);

        Task<int> AddReviewAsync(Review review);

        Task<bool> UpdateReviewAsync(Review review);

        Task<bool> DeleteReviewAsync(int id);
    }
}
