using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface IRefreshTokenDataAccess
    {
        Task<RefreshToken> GetById(int refreshTokenId);
        Task<RefreshToken> GetByToken(string token);
        Task<IEnumerable<RefreshToken>> GetByUserId(int userId);    
        Task<IEnumerable<RefreshToken>> GetActiveByUserId(int userId);
        Task<int> Insert(RefreshToken refreshToken);
        Task Revoke(int refreshTokenId, string replacedByToken = null);
        Task RevokeAllByUserId(int userId);
        Task DeleteExpired();
    }
}
