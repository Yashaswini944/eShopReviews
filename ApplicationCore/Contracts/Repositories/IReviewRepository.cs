using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicationCore.Entities;

namespace ApplicationCore.Contracts.Repositories
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetReviewsByProductAsync(int productId);

        Task<Review> GetReviewByIdAsync(int id);

        Task<int> CreateReviewAsync(Review review);

        Task<bool> UpdateReviewAsync(Review review);

        Task<bool> DeleteReviewAsync(int id);
    }
}
