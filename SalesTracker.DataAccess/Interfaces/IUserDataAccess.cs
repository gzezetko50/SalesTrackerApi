using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface IUserDataAccess
    {
        Task<User> GetById(int userId);
        Task<User> GetByUsername(string username);
        Task<User> GetBySalespersonId(int salespersonId);
        Task<IEnumerable<User>> GetAll();
        Task<int> Insert(User user);
        Task Update(User user);
        Task UpdatePassword(int userId, string passwordHash);
        Task UpdateLastLogin(int userId);
        Task Delete(int userId);
    }
}
