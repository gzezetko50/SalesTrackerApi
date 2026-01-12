using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface ISalespersonDataAccess
    {
        Task<Salesperson> GetById(int salespersonId);
        Task<IEnumerable<Salesperson>> GetAll();
        Task<IEnumerable<Salesperson>> GetByManager(int managerId);
        Task<IEnumerable<Salesperson>> GetActiveOnly();
        Task<IEnumerable<Salesperson>> Search(string searchTerm);
        Task<bool> Exists(string firstName, string lastName);
        Task<int> Insert(Salesperson salesperson);
        Task<bool> Update(Salesperson salesperson);
        Task<bool> Delete(int salespersonId);
        Task<bool> Terminate(int salespersonId, DateTime terminationDate);
    }
}
