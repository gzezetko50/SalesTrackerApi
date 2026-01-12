using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface ICustomerPhoneDataAccess
    {
        Task<CustomerPhone> GetById(int phoneId);
        Task<IEnumerable<CustomerPhone>> GetByCustomer(int customerId);
        Task<CustomerPhone> GetPrimaryPhone(int customerId);
        Task<int> Insert(CustomerPhone phone);
        Task<bool> Update(CustomerPhone phone);
        Task<bool> Delete(int phoneId);
        Task<bool> SetAsPrimary(int phoneId, int customerId);
    }
}
