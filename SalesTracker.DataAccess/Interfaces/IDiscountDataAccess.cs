using SalesTracker.DataAccess.Models;

namespace SalesTracker.DataAccess.Interfaces
{
    public interface IDiscountDataAccess
    {
        Task<Discount> GetById(int discountId);
        Task<IEnumerable<Discount>> GetAll();
        Task<IEnumerable<Discount>> GetByProduct(int productId);
        Task<IEnumerable<Discount>> GetActiveDiscounts(DateTime asOfDate);
        Task<Discount> GetActiveDiscountForProduct(int productId, DateTime asOfDate);
        Task<int> Insert(Discount discount);
        Task<bool> Update(Discount discount);
        Task<bool> Delete(int discountId);
    }
}
