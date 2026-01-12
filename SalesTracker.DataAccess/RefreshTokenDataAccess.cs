using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class RefreshTokenDataAccess : DataAccessBase, IRefreshTokenDataAccess
    {
        public RefreshTokenDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory) { }

        public async Task<RefreshToken> GetById(int refreshTokenId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<RefreshToken>(RefreshTokenQueries.GetById, new { RefreshTokenId = refreshTokenId });
        }

        public async Task<RefreshToken> GetByToken(string token)
        {
            await using var conn = await GetConnection();
            return await conn.QueryFirstOrDefaultAsync<RefreshToken>(RefreshTokenQueries.GetByToken, new { Token = token });
        }

        public async Task<IEnumerable<RefreshToken>> GetByUserId(int userId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<RefreshToken>(RefreshTokenQueries.GetByUserId, new { UserId = userId });
        }

        public async Task<IEnumerable<RefreshToken>> GetActiveByUserId(int userId)
        {
            await using var conn = await GetConnection();
            return await conn.QueryAsync<RefreshToken>(RefreshTokenQueries.GetActiveByUserId, new { UserId = userId });
        }

        public async Task<int> Insert(RefreshToken refreshToken)
        {
            await using var conn = await GetConnection();
            return await conn.QuerySingleAsync<int>(RefreshTokenQueries.Insert, refreshToken);
        }

        public async Task Revoke(int refreshTokenId, string replacedByToken = null)
        {
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(RefreshTokenQueries.Revoke, new { RefreshTokenId = refreshTokenId, ReplacedByToken = replacedByToken });
        }

        public async Task RevokeAllByUserId(int userId)
        {
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(RefreshTokenQueries.RevokeAllByUserId, new { UserId = userId });
        }

        public async Task DeleteExpired()
        {
            await using var conn = await GetConnection();
            await conn.ExecuteAsync(RefreshTokenQueries.DeleteExpired);
        }
    }
}