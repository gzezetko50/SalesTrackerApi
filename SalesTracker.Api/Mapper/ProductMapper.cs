using SalesTracker.Api.Models.ApiModels;
using SalesTracker.DataAccess.Models;

namespace SalesTracker.Api.Mapper
{
    public static class ProductMapper
    {
        public static ProductDto ToProductDto(this Product product)
        {
            if (product == null)
                return null;

            return new ProductDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                ManufacturerId = product.ManufacturerId,
                ManufacturerName = product.ManufacturerName,
                StyleId = product.StyleId,
                StyleName = product.StyleName,
                PurchasePrice = product.PurchasePrice,
                SalePrice = product.SalePrice,
                QtyOnHand = product.QtyOnHand,
                CommissionPercentage = product.CommissionPercentage,
                StatusId = product.StatusId
            };
        }

        public static Product ToProduct(this ProductDto dto)
        {
            if (dto == null)
                return null;

            return new Product
            {
                ProductId = dto.ProductId,
                Name = dto.Name,
                ManufacturerId = dto.ManufacturerId,
                StyleId = dto.StyleId,
                PurchasePrice = dto.PurchasePrice,
                SalePrice = dto.SalePrice,
                QtyOnHand = dto.QtyOnHand,
                CommissionPercentage = dto.CommissionPercentage,
                StatusId = dto.StatusId
            };
        }
    }
}
