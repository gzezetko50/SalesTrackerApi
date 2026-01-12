using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class ManufacturerDataAccess : DataAccessBase, IManufacturerDataAccess
    {
        public ManufacturerDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<Manufacturer> GetById(int manufacturerId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Manufacturer>(
                ManufacturerQueries.SelectById,
                new { ManufacturerId = manufacturerId });
        }

        public async Task<IEnumerable<Manufacturer>> GetAll()
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<Manufacturer>(ManufacturerQueries.SelectAll);
        }

        public async Task<bool> Exists(string manufacturerName)
        {
            await using var conn = await GetConnection();
            var result = await conn.ExecuteScalarAsync<int>(
                ManufacturerQueries.CheckExists,
                new { ManufacturerName = manufacturerName });
            return result == 1;
        }

        public async Task<int> Insert(Manufacturer manufacturer)
        {
            if (await Exists(manufacturer.ManufacturerName))
            {
                throw new InvalidOperationException(
                    $"A manufacturer with name '{manufacturer.ManufacturerName}' already exists.");
            }

            manufacturer.CreatedDate = DateTime.UtcNow;
            manufacturer.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(ManufacturerQueries.Insert, manufacturer);
            manufacturer.ManufacturerId = id;
            return id;
        }

        public async Task<bool> Update(Manufacturer manufacturer)
        {
            manufacturer.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(ManufacturerQueries.Update, manufacturer);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int manufacturerId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                ManufacturerQueries.Delete,
                new { ManufacturerId = manufacturerId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }
    }
}
