using SalesTracker.Api.Models.ApiModels;
using SalesTracker.DataAccess.Models;

namespace SalesTracker.Api.Mapper
{
    public static class DiscountMapper
    {
        public static DiscountDto ToDiscountDto(this Discount discount)
        {
            if (discount == null)
                return null;

            return new DiscountDto
            {
                DiscountId = discount.DiscountId,
                ProductId = discount.ProductId,
                BeginDate = discount.BeginDate,
                EndDate = discount.EndDate,
                DiscountPercentage = discount.DiscountPercentage,
                StatusId = discount.StatusId
            };
        }

        public static Discount ToDiscount(this DiscountDto dto)
        {
            if (dto == null)
                return null;

            return new Discount
            {
                DiscountId = dto.DiscountId,
                ProductId = dto.ProductId,
                BeginDate = dto.BeginDate,
                EndDate = dto.EndDate,
                DiscountPercentage = dto.DiscountPercentage,
                StatusId = dto.StatusId
            };
        }
    }
}
