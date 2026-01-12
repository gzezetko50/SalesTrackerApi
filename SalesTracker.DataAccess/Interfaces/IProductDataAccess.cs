using SalesTracker.DataAccess.Models;
using System.Threading.Tasks;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface IProductDataAccess
    {
        Task<Product> GetById(int productId);
        Task<IEnumerable<Product>> GetAll();
        Task<IEnumerable<Product>> GetByManufacturer(int manufacturerId);
        Task<bool> Exists(string name);
        Task<int> Insert(Product product);
        Task<bool> Update(Product product);
        Task<bool> Delete(int productId);
        Task<bool> UpdateQuantity(int productId, int quantityChange);
    }
}
