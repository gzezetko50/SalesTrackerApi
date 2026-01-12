using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface IProductStyleDataAccess
    {
        Task<ProductStyle> GetById(int styleId);
        Task<IEnumerable<ProductStyle>> GetAll();
        Task<bool> Exists(string styleName);
        Task<int> Insert(ProductStyle productStyle);
        Task<bool> Update(ProductStyle productStyle);
        Task<bool> Delete(int styleId);
    }
}
