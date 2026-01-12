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
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerDataAccess _customerDataAccess;
        public CustomersController(ICustomerDataAccess customerDataAccess)
        {
            _customerDataAccess = customerDataAccess;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await    _customerDataAccess.GetAll();
            return Ok(customers.Select(c => c.ToCustomerDto()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _customerDataAccess.GetById(id);
            if (customer == null)
                return NotFound(new { message = "Customer not found" });
            return Ok(customer.ToCustomerDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerDto customerDto)
        {
            var customer = customerDto.ToCustomer();
            var customerId = await   _customerDataAccess.Insert(customer);
            customerDto.CustomerId = customerId;
            return CreatedAtAction(nameof(GetById), new { id = customerId }, customerDto);
        }

        [HttpPut("{id}")]
        public  async Task<IActionResult> Update(int id, [FromBody] CustomerDto customerDto)
        {
            if (id != customerDto.CustomerId)
                return BadRequest(new { message = "ID mismatch" });

            var existing = await _customerDataAccess.GetById(id);
            if (existing == null)
                return NotFound(new { message = "Customer not found" });

            var customer = customerDto.ToCustomer();
            await _customerDataAccess.Update(customer);
            return Ok(customerDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _customerDataAccess.GetById(id);
            if (existing == null)
                return NotFound(new { message = "Customer not found" });

            await _customerDataAccess.Delete(id);
            return NoContent();
        }
    }
}
