using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface ISalespersonAddressDataAccess
    {
        Task<SalespersonAddress> GetById(int addressId);
        Task<IEnumerable<SalespersonAddress>> GetBySalesperson(int salespersonId);
        Task<SalespersonAddress> GetPrimaryAddress(int salespersonId);
        Task<int> Insert(SalespersonAddress address);
        Task<bool> Update(SalespersonAddress address);
        Task<bool> Delete(int addressId);
        Task<bool> SetAsPrimary(int addressId, int salespersonId);
    }
}
