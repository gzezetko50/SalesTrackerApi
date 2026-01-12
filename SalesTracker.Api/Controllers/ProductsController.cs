using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesTracker.Api.Mapper;
using SalesTracker.Api.Models.ApiModels;
using SalesTracker.DataAccess.Interfaces;

namespace SalesTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductDataAccess _productDataAccess;

        public ProductsController(IProductDataAccess productDataAccess)
        {
            _productDataAccess = productDataAccess;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productDataAccess.GetAll();
            return Ok(products.Select(p => p.ToProductDto()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productDataAccess.GetById(id);
            if (product == null)
                return NotFound(new { message = "Product not found" });
            return Ok(product.ToProductDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDto productDto)
        {
            if (id != productDto.ProductId)
                return BadRequest(new { message = "ID mismatch" });

            var existing = await _productDataAccess.GetById(id);
            if (existing == null)
                return NotFound(new { message = "Product not found" });

            var product = productDto.ToProduct();
            await _productDataAccess.Update(product);
            return Ok(productDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductDto productDto)
        {
            var product = productDto.ToProduct();
            var createdId = await _productDataAccess.Insert(product);
            productDto.ProductId = createdId;
            return CreatedAtAction(nameof(GetById), new { id = createdId }, productDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _productDataAccess.GetById(id);
            if (existing == null)
                return NotFound(new { message = "Product not found" });

            await _productDataAccess.Delete(id);
            return NoContent();
        }
    }
}
