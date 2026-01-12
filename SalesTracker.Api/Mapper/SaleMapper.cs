using SalesTracker.Api.Models.ApiModels;
using SalesTracker.DataAccess.Models;

namespace SalesTracker.Api.Mapper
{
    public static class SaleMapper
    {
        public static SaleDto ToSaleDto(this Sale sale)
        {
            if (sale == null)
                return null;

            return new SaleDto
            {
                SalesId = sale.SalesId,
                ProductId = sale.ProductId,
                SalespersonId = sale.SalespersonId,
                CustomerId = sale.CustomerId,
                SalesDate = sale.SalesDate,
                Quantity = sale.Quantity,
                UnitPrice = sale.UnitPrice,
                TotalPrice = sale.TotalPrice,
                CommissionAmount = sale.CommissionAmount,
                StatusId = sale.StatusId
            };
        }

        public static Sale ToSale(this SaleDto dto)
        {
            if (dto == null)
                return null;

            return new Sale
            {
                SalesId = dto.SalesId,
                ProductId = dto.ProductId,
                SalespersonId = dto.SalespersonId,
                CustomerId = dto.CustomerId,
                SalesDate = dto.SalesDate,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalPrice = dto.TotalPrice,
                CommissionAmount = dto.CommissionAmount,
                StatusId = dto.StatusId
            };
        }
    }
}
