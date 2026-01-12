using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class CustomerPhoneDataAccess : DataAccessBase, ICustomerPhoneDataAccess
    {
        public CustomerPhoneDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<CustomerPhone> GetById(int phoneId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<CustomerPhone>(
                CustomerPhoneQueries.SelectById,
                new { PhoneId = phoneId });
        }

        public async Task<IEnumerable<CustomerPhone>> GetByCustomer(int customerId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<CustomerPhone>(
                CustomerPhoneQueries.SelectByCustomer,
                new { CustomerId = customerId });
        }

        public async Task<CustomerPhone> GetPrimaryPhone(int customerId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<CustomerPhone>(
                CustomerPhoneQueries.SelectPrimaryPhone,
                new { CustomerId = customerId });
        }

        public async Task<int> Insert(CustomerPhone phone)
        {
            phone.CreatedDate = DateTime.UtcNow;
            phone.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(CustomerPhoneQueries.Insert, phone);
            phone.PhoneId = id;
            return id;
        }

        public async Task<bool> Update(CustomerPhone phone)
        {
            phone.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(CustomerPhoneQueries.Update, phone);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int phoneId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                CustomerPhoneQueries.Delete,
                new { PhoneId = phoneId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }

        public async Task<bool> SetAsPrimary(int phoneId, int customerId)
        {
            var now = DateTime.UtcNow;
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(
                CustomerPhoneQueries.ClearPrimaryFlag,
                new { CustomerId = customerId, ModifiedDate = now });

            var rowsAffected = await conn.ExecuteAsync(
                CustomerPhoneQueries.SetAsPrimary,
                new { PhoneId = phoneId, ModifiedDate = now });
            return rowsAffected > 0;
        }
    }
}
