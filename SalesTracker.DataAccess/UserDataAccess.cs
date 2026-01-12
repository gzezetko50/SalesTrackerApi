using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class UserDataAccess : DataAccessBase, IUserDataAccess
    {
        public UserDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<User> GetById(int userId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<User>(UserQueries.GetById, new { UserId = userId });
        }

        public async Task<User> GetByUsername(string username)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<User>(UserQueries.GetByUsername, new { Username = username });
        }

        public async Task<User> GetBySalespersonId(int salespersonId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<User>(UserQueries.GetBySalespersonId, new { SalespersonId = salespersonId });
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<User>(UserQueries.GetAll);
        }

        public async Task<int> Insert(User user)
        {
            await using var conn = await GetConnection();
            return await conn.QuerySingleAsync<int>(UserQueries.Insert, user);
        }

        public async Task Update(User user)
        {
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(UserQueries.Update, user);
        }

        public async Task UpdatePassword(int userId, string passwordHash)
        {
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(UserQueries.UpdatePassword, new { UserId = userId, PasswordHash = passwordHash });
        }

        public async Task UpdateLastLogin(int userId)
        {
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(UserQueries.UpdateLastLogin, new { UserId = userId });
        }

        public async Task Delete(int userId)
        {
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(UserQueries.Delete, new { UserId = userId });
        }
    }
}
