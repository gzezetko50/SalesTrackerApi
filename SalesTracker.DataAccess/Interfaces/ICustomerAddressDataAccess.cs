using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface ICustomerAddressDataAccess
    {
        Task<int> Insert(CustomerAddress address);
        Task<bool> Update(CustomerAddress address);
        Task<bool> Delete(int addressId);
        Task<bool> SetAsPrimary(int addressId, int customerId);
    }
}
