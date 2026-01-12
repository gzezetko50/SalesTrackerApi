using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class SalespersonPhoneDataAccess : DataAccessBase, ISalespersonPhoneDataAccess
    {
        public SalespersonPhoneDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<SalespersonPhone> GetById(int phoneId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<SalespersonPhone>(
                SalespersonPhoneQueries.SelectById,
                new { PhoneId = phoneId });
        }

        public async Task<IEnumerable<SalespersonPhone>> GetBySalesperson(int salespersonId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<SalespersonPhone>(
                SalespersonPhoneQueries.SelectBySalesperson,
                new { SalespersonId = salespersonId });
        }

        public async Task<SalespersonPhone> GetPrimaryPhone(int salespersonId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<SalespersonPhone>(
                SalespersonPhoneQueries.SelectPrimaryPhone,
                new { SalespersonId = salespersonId });
        }

        public async Task<int> Insert(SalespersonPhone phone)
        {
            phone.CreatedDate = DateTime.UtcNow;
            phone.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(SalespersonPhoneQueries.Insert, phone);
            phone.PhoneId = id;
            return id;
        }

        public async Task<bool> Update(SalespersonPhone phone)
        {
            phone.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(SalespersonPhoneQueries.Update, phone);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int phoneId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                SalespersonPhoneQueries.Delete,
                new { PhoneId = phoneId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }

        public async Task<bool> SetAsPrimary(int phoneId, int salespersonId)
        {
            var now = DateTime.UtcNow;
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(
                SalespersonPhoneQueries.ClearPrimaryFlag,
                new { SalespersonId = salespersonId, ModifiedDate = now });

            var rowsAffected = await conn.ExecuteAsync(
                SalespersonPhoneQueries.SetAsPrimary,
                new { PhoneId = phoneId, ModifiedDate = now });
            return rowsAffected > 0;
        }
    }
}
