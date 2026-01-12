using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class SaleDataAccess : DataAccessBase, ISaleDataAccess
    {
        public SaleDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<Sale> GetById(int salesId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Sale>(
                SaleQueries.SelectById,
                new { SalesId = salesId });
        }

        public async Task<IEnumerable<Sale>> GetAll()
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Sale>(SaleQueries.SelectAll);
        }

        public async Task<IEnumerable<Sale>> GetByProduct(int productId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Sale>(
                SaleQueries.SelectByProduct,
                new { ProductId = productId });
        }

        public async Task<IEnumerable<Sale>> GetBySalesperson(int salespersonId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Sale>(
                SaleQueries.SelectBySalesperson,
                new { SalespersonId = salespersonId });
        }

        public async Task<IEnumerable<Sale>> GetByCustomer(int customerId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Sale>(
                SaleQueries.SelectByCustomer,
                new { CustomerId = customerId });
        }

        public async Task<IEnumerable<Sale>> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Sale>(
                SaleQueries.SelectByDateRange,
                new { StartDate = startDate, EndDate = endDate });
        }

        public async Task<int> Insert(Sale sale)
        {
            sale.CreatedDate = DateTime.UtcNow;
            sale.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(SaleQueries.Insert, sale);
            sale.SalesId = id;
            return id;
        }

        public async Task<bool> Update(Sale sale)
        {
            sale.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(SaleQueries.Update, sale);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int salesId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                SaleQueries.Delete,
                new { SalesId = salesId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }
    }
}
