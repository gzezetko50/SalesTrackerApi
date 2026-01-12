using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface IManufacturerDataAccess
    {
        Task<Manufacturer> GetById(int manufacturerId);
        Task<IEnumerable<Manufacturer>> GetAll();
        Task<bool> Exists(string manufacturerName);
        Task<int> Insert(Manufacturer manufacturer);
        Task<bool> Update(Manufacturer manufacturer);
        Task<bool> Delete(int manufacturerId);
    }
}
