using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface ISalespersonPhoneDataAccess
    {
        Task<SalespersonPhone> GetById(int phoneId);
        Task<IEnumerable<SalespersonPhone>> GetBySalesperson(int salespersonId);
        Task<SalespersonPhone> GetPrimaryPhone(int salespersonId);
        Task<int> Insert(SalespersonPhone phone);
        Task<bool> Update(SalespersonPhone phone);
        Task<bool> Delete(int phoneId);
        Task<bool> SetAsPrimary(int phoneId, int salespersonId);
    }
}
