using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesTracker.Api.Extensions;
using SalesTracker.Api.Mapper;
using SalesTracker.Api.Models;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using System.Threading.Tasks;

namespace SalesTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SalesController : ControllerBase
    {
        private readonly ISaleDataAccess _saleDataAccess;
        private readonly IProductDataAccess _productDataAccess;
        private readonly ICustomerDataAccess _customerDataAccess;
        private readonly ISalespersonDataAccess _salespersonDataAccess;

        public SalesController(
            ISaleDataAccess saleDataAccess,
            IProductDataAccess productDataAccess,
            ICustomerDataAccess customerDataAccess,
            ISalespersonDataAccess salespersonDataAccess)
        {
            _productDataAccess = productDataAccess;
            _saleDataAccess = saleDataAccess;
            _customerDataAccess = customerDataAccess;
            _salespersonDataAccess = salespersonDataAccess;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var sales = await _saleDataAccess.GetAll();

            if (startDate.HasValue)
                sales = sales.Where(s => s.SalesDate >= startDate.Value).ToList();
            if (endDate.HasValue)
                sales = sales.Where(s => s.SalesDate <= endDate.Value).ToList();

            var products = (await _productDataAccess.GetAll()).ToDictionary(p => p.ProductId);
            var customers = (await _customerDataAccess.GetAll()).ToDictionary(c => c.CustomerId);
            var salespersons = (await _salespersonDataAccess.GetAll()).ToDictionary(s => s.SalespersonId);

            var result = sales.Select(s =>
            {
                var product = products.GetValueOrDefault(s.ProductId);
                var customer = customers.GetValueOrDefault(s.CustomerId);
                var salesperson = salespersons.GetValueOrDefault(s.SalespersonId);

                var salePrice = product?.SalePrice ?? 0;
                var commissionPercentage = product?.CommissionPercentage ?? 0;
                var commissionAmount = salePrice * (commissionPercentage / 100);

                return new SaleListItem
                {
                    SaleId = s.SalesId,
                    SalesDate = s.SalesDate,
                    ProductName = product?.Name ?? "Unknown",
                    SalePrice = salePrice,
                    CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : "Unknown",
                    SalespersonName = salesperson != null ? $"{salesperson.FirstName} {salesperson.LastName}" : "Unknown",
                    SalespersonId = salesperson?.SalespersonId ?? 0,
                    IsSalespersonActive = salesperson.IsSalespersonActive(),
                    CommissionPercentage = commissionPercentage,
                    CommissionAmount = commissionAmount
                };
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sale = await _saleDataAccess.GetById(id);
            if (sale == null)
                return NotFound(new { message = "Sale not found" });
            return Ok(sale.ToSaleDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSaleRequest request)
        {
            var product = await _productDataAccess.GetById(request.ProductId);
            if (product == null)
                return BadRequest(new { message = "Product not found" });

            var salesperson = await _salespersonDataAccess.GetById(request.SalespersonId);
            if (salesperson == null)
                return BadRequest(new { message = "Salesperson not found" });

            var customer = await _customerDataAccess.GetById(request.CustomerId);
            if (customer == null)
                return BadRequest(new { message = "Customer not found" });

            var sale = new Sale
            {
                ProductId = request.ProductId,
                SalespersonId = request.SalespersonId,
                CustomerId = request.CustomerId,
                SalesDate = request.SalesDate
            };

            var salesId = await _saleDataAccess.Insert(sale);
            sale.SalesId = salesId;

            return CreatedAtAction(nameof(GetById), new { id = salesId }, sale.ToSaleDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _salespersonDataAccess.GetById(id);
            if (existing == null)
                return NotFound(new { message = "Product not found" });

            await _salespersonDataAccess.Delete(id);
            return NoContent();
        }
    }
}
