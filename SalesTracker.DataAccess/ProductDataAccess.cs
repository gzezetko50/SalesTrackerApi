using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class ProductDataAccess : DataAccessBase, IProductDataAccess
    {
        public ProductDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<Product> GetById(int productId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Product>(
                ProductQueries.SelectById,
                new { ProductId = productId });
        }

        public async Task<IEnumerable<Product>> GetAll()
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Product>(ProductQueries.SelectAll);
        }

        public async Task<IEnumerable<Product>> GetByManufacturer(int manufacturerId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Product>(
                ProductQueries.SelectByManufacturer,
                new { ManufacturerId = manufacturerId });
        }

        public async Task<bool> Exists(string name)
        {
            await using var conn = await GetConnection();
            var result = await conn.ExecuteScalarAsync<int>(
                ProductQueries.CheckExists,
                new { Name = name });
            return result == 1;
        }

        public async Task<int> Insert(Product product)
        {
            if (await Exists(product.Name))
            {
                throw new InvalidOperationException(
                    $"A product with name '{product.Name}' and manufacturer ID '{product.ManufacturerId}' already exists.");
            }

            product.CreatedDate = DateTime.UtcNow;
            product.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(ProductQueries.Insert, product);
            product.ProductId = id;
            return id;
        }

        public async Task<bool> Update(Product product)
        {
            product.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(ProductQueries.Update, product);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int productId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                ProductQueries.Delete,
                new { ProductId = productId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }

        public async Task<bool> UpdateQuantity(int productId, int quantityChange)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                ProductQueries.UpdateQuantity,
                new { ProductId = productId, QuantityChange = quantityChange, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }
    }
}
