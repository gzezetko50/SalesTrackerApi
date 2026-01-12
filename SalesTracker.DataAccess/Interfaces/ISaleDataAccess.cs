using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface ISaleDataAccess
    {
        Task<Sale> GetById(int salesId);
        Task<IEnumerable<Sale>> GetAll();
        Task<IEnumerable<Sale>> GetByProduct(int productId);
        Task<IEnumerable<Sale>> GetBySalesperson(int salespersonId);
        Task<IEnumerable<Sale>> GetByCustomer(int customerId);
        Task<IEnumerable<Sale>> GetByDateRange(DateTime startDate, DateTime endDate);
        Task<int> Insert(Sale sale);
        Task<bool> Update(Sale sale);
        Task<bool> Delete(int salesId);
    }
}
