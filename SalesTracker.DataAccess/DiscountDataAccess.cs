using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class DiscountDataAccess : DataAccessBase, IDiscountDataAccess
    {
        public DiscountDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<Discount> GetById(int discountId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Discount>(
                DiscountQueries.SelectById,
                new { DiscountId = discountId });
        }

        public async Task<IEnumerable<Discount>> GetAll()
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Discount>(DiscountQueries.SelectAll);
        }

        public async Task<IEnumerable<Discount>> GetByProduct(int productId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Discount>(
                DiscountQueries.SelectByProduct,
                new { ProductId = productId });
        }

        public async Task<IEnumerable<Discount>> GetActiveDiscounts(DateTime asOfDate)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Discount>(
                DiscountQueries.SelectActiveDiscounts,
                new { AsOfDate = asOfDate });
        }

        public async Task<Discount> GetActiveDiscountForProduct(int productId, DateTime asOfDate)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Discount>(
                DiscountQueries.SelectActiveDiscountForProduct,
                new { ProductId = productId, AsOfDate = asOfDate });
        }

        public async Task<int> Insert(Discount discount)
        {
            discount.CreatedDate = DateTime.UtcNow;
            discount.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(DiscountQueries.Insert, discount);
            discount.DiscountId = id;
            return id;
        }

        public async Task<bool> Update(Discount discount)
        {
            discount.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(DiscountQueries.Update, discount);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int discountId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                DiscountQueries.Delete,
                new { DiscountId = discountId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }
    }
}
