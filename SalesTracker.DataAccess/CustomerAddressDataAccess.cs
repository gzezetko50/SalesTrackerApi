using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class CustomerAddressDataAccess : DataAccessBase, ICustomerAddressDataAccess
    {
        public CustomerAddressDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<int> Insert(CustomerAddress address)
        {
            address.CreatedDate = DateTime.UtcNow;
            address.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(CustomerAddressQueries.Insert, address);
            address.AddressId = id;
            return id;
        }

        public async Task<bool> Update(CustomerAddress address)
        {
            address.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(CustomerAddressQueries.Update, address);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int addressId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                CustomerAddressQueries.Delete,
                new { AddressId = addressId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }

        public async Task<bool> SetAsPrimary(int addressId, int customerId)
        {
            var now = DateTime.UtcNow;
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(
                CustomerAddressQueries.ClearPrimaryFlag,
                new { CustomerId = customerId, ModifiedDate = now });

            var rowsAffected = await conn.ExecuteAsync(
                CustomerAddressQueries.SetAsPrimary,
                new { AddressId = addressId, ModifiedDate = now });
            return rowsAffected > 0;
        }
    }
}
