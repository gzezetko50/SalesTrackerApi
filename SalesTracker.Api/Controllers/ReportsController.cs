using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesTracker.Api.Extensions;
using SalesTracker.Api.Models;
using SalesTracker.DataAccess.Interfaces;
using System.Threading.Tasks;

namespace SalesTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly ISaleDataAccess _saleDataAccess;
        private readonly IProductDataAccess _productDataAccess;
        private readonly ISalespersonDataAccess _salespersonDataAccess;

        public ReportsController(
            ISaleDataAccess saleDataAccess,
            IProductDataAccess productDataAccess,
            ISalespersonDataAccess salespersonDataAccess)
        {
            _saleDataAccess = saleDataAccess;
            _productDataAccess = productDataAccess;
            _salespersonDataAccess = salespersonDataAccess;
        }

        [HttpGet("quarterly-commission")]
        public async Task<IActionResult> GetQuarterlyCommission([FromQuery] int? year, [FromQuery] int? quarter)
        {
            var reportYear = year ?? DateTime.UtcNow.Year;
            var reportQuarter = quarter ?? ((DateTime.UtcNow.Month - 1) / 3 + 1);

            // Calculate month range for the quarter
            var startMonth = (reportQuarter - 1) * 3 + 1;
            var endMonth = startMonth + 2;

            var sales = (await _saleDataAccess.GetAll())
                .Where(s => s.SalesDate.Year == reportYear &&
                            s.SalesDate.Month >= startMonth &&
                            s.SalesDate.Month <= endMonth)
                .ToList();

            var products = (await _productDataAccess.GetAll()).ToDictionary(p => p.ProductId);
            var salespersons = await _salespersonDataAccess.GetAll();

            var report = new QuarterlyCommissionReport
            {
                Year = reportYear,
                Salespersons = salespersons.Select(sp =>
                {
                    var spSales = sales.Where(s => s.SalespersonId == sp.SalespersonId).ToList();

                    var totalSales = spSales.Sum(s =>
                    {
                        var product = products.GetValueOrDefault(s.ProductId);
                        return product?.SalePrice ?? 0;
                    });

                    var totalCommission = spSales.Sum(s =>
                    {
                        var product = products.GetValueOrDefault(s.ProductId);
                        if (product == null) return 0;
                        return product.SalePrice * (product.CommissionPercentage / 100);
                    });

                    return new SalespersonQuarterlyCommission
                    {
                        SalespersonId = sp.SalespersonId,
                        SalespersonName = $"{sp.FirstName} {sp.LastName}",
                        IsSalespersonActive = sp.IsSalespersonActive(),
                        TotalSales = totalSales,
                        TotalCommission = totalCommission
                    };
                }).ToList()
            };

            return Ok(report);
        }
    }
}