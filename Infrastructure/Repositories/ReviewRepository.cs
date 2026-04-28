using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Dapper;
using ApplicationCore.Contracts.Repositories;
using ApplicationCore.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly DapperConnectionFactory _connectionFactory;

        public ReviewRepository(DapperConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Review>> GetReviewsByProductAsync(int productId)
        {
            const string sql = @"
                SELECT Id, ProductId, Rating, Comment, UserName, CreatedAt, UpdatedAt
                FROM Reviews
                WHERE ProductId = @ProductId
                ORDER BY CreatedAt DESC;";

            using var connection = _connectionFactory.CreateConnection();
            var result = await connection.QueryAsync<Review>(sql, new { ProductId = productId });
            return result;
        }

        public async Task<Review> GetReviewByIdAsync(int id)
        {
            const string sql = @"
                SELECT Id, ProductId, Rating, Comment, UserName, CreatedAt, UpdatedAt
                FROM Reviews
                WHERE Id = @Id;";

            using var connection = _connectionFactory.CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<Review>(sql, new { Id = id });
            return result;
        }

        public async Task<int> CreateReviewAsync(Review review)
        {
            const string sql = @"
                INSERT INTO Reviews (ProductId, Rating, Comment, UserName, CreatedAt)
                VALUES (@ProductId, @Rating, @Comment, @UserName, @CreatedAt);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            using var connection = _connectionFactory.CreateConnection();
            var id = await connection.ExecuteScalarAsync<int>(sql, review);
            return id;
        }

        public async Task<bool> UpdateReviewAsync(Review review)
        {
            const string sql = @"
                UPDATE Reviews
                SET Rating = @Rating,
                    Comment = @Comment,
                    UpdatedAt = @UpdatedAt
                WHERE Id = @Id;";

            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.ExecuteAsync(sql, review);
            return rows > 0;
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            const string sql = @"DELETE FROM Reviews WHERE Id = @Id;";

            using var connection = _connectionFactory.CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }
    }
}
