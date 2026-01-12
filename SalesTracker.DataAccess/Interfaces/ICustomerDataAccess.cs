using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface ICustomerDataAccess
    {
        Task<Customer> GetById(int customerId);
        Task<IEnumerable<Customer>> GetAll();
        Task<IEnumerable<Customer>> Search(string searchTerm);
        Task<int> Insert(Customer customer);
        Task<bool> Update(Customer customer);
        Task<bool> Delete(int customerId);
    }
}
