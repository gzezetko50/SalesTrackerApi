using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class ProductStyleDataAccess : DataAccessBase, IProductStyleDataAccess
    {
        public ProductStyleDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<ProductStyle> GetById(int styleId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<ProductStyle>(
                ProductStyleQueries.SelectById,
                new { StyleId = styleId });
        }

        public async Task<IEnumerable<ProductStyle>> GetAll()
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<ProductStyle>(ProductStyleQueries.SelectAll);
        }

        public async Task<bool> Exists(string styleName)
        {
            await using var conn = await GetConnection();
            var result = await conn.ExecuteScalarAsync<int>(
                ProductStyleQueries.CheckExists,
                new { StyleName = styleName });
            return result == 1;
        }

        public async Task<int> Insert(ProductStyle productStyle)
        {
            if (await Exists(productStyle.StyleName))
            {
                throw new InvalidOperationException(
                    $"A product style with name '{productStyle.StyleName}' already exists.");
            }

            productStyle.CreatedDate = DateTime.UtcNow;
            productStyle.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(ProductStyleQueries.Insert, productStyle);
            productStyle.StyleId = id;
            return id;
        }

        public async Task<bool> Update(ProductStyle productStyle)
        {
            productStyle.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(ProductStyleQueries.Update, productStyle);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int styleId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                ProductStyleQueries.Delete,
                new { StyleId = styleId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }
    }
}
