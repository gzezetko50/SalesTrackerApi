using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class SalespersonAddressDataAccess : DataAccessBase, ISalespersonAddressDataAccess
    {
        public SalespersonAddressDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<SalespersonAddress> GetById(int addressId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<SalespersonAddress>(
                SalespersonAddressQueries.SelectById,
                new { AddressId = addressId });
        }

        public async Task<IEnumerable<SalespersonAddress>> GetBySalesperson(int salespersonId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<SalespersonAddress>(
                SalespersonAddressQueries.SelectBySalesperson,
                new { SalespersonId = salespersonId });
        }

        public async Task<SalespersonAddress> GetPrimaryAddress(int salespersonId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<SalespersonAddress>(
                SalespersonAddressQueries.SelectPrimaryAddress,
                new { SalespersonId = salespersonId });
        }

        public async Task<int> Insert(SalespersonAddress address)
        {
            address.CreatedDate = DateTime.UtcNow;
            address.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(SalespersonAddressQueries.Insert, address);
            address.AddressId = id;
            return id;
        }

        public async Task<bool> Update(SalespersonAddress address)
        {
            address.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(SalespersonAddressQueries.Update, address);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int addressId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                SalespersonAddressQueries.Delete,
                new { AddressId = addressId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }

        public async Task<bool> SetAsPrimary(int addressId, int salespersonId)
        {
            var now = DateTime.UtcNow;
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(
                SalespersonAddressQueries.ClearPrimaryFlag,
                new { SalespersonId = salespersonId, ModifiedDate = now });

            var rowsAffected = await conn.ExecuteAsync(
                SalespersonAddressQueries.SetAsPrimary,
                new { AddressId = addressId, ModifiedDate = now });
            return rowsAffected > 0;
        }
    }
}
