using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesTracker.Api.Mapper;
using SalesTracker.Api.Models.ApiModels;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using System.Threading.Tasks;

namespace SalesTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SalespersonsController : ControllerBase
    {
        private readonly ISalespersonDataAccess _salespersonDataAccess;
        private readonly ISalespersonAddressDataAccess _salespersonAddressDataAccess;
        private readonly IConfiguration _configuration;
        private readonly ISalespersonPhoneDataAccess _salespersonPhoneDataAccess;
        private readonly IUserDataAccess _userDataAccess;

        public SalespersonsController(
            ISalespersonDataAccess salespersonDataAccess,
            IConfiguration configuration,
            ISalespersonAddressDataAccess salespersonAddressDataAccess,
            ISalespersonPhoneDataAccess salespersonPhoneDataAccess,
            IUserDataAccess userDataAccess)
        {
            _salespersonDataAccess = salespersonDataAccess;
            _configuration = configuration;
            _salespersonAddressDataAccess = salespersonAddressDataAccess;
            _salespersonPhoneDataAccess = salespersonPhoneDataAccess;
            _userDataAccess = userDataAccess;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var salespersons = await _salespersonDataAccess.GetAll();
            return Ok(salespersons.Select(s => s.ToSalespersonDto()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var salesperson = await _salespersonDataAccess.GetById(id);
            if (salesperson == null)
                return NotFound(new { message = "Salesperson not found" });
            return Ok(salesperson.ToSalespersonDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SalespersonDto salespersonDto)
        {
            var salesperson = salespersonDto.ToSalesperson();
            var salespersonId = await _salespersonDataAccess.Insert(salesperson);
            salesperson.SalespersonId = salespersonId;
            salespersonDto.SalespersonId = salespersonId;

            // Insert addresses
            if (salespersonDto.Addresses != null && salespersonDto.Addresses.Any())
            {
                foreach (var addressDto in salespersonDto.Addresses)
                {
                    var address = addressDto.ToSalespersonAddress(salespersonId);
                    await _salespersonAddressDataAccess.Insert(address);
                }
            }

            // Insert phones
            if (salespersonDto.Phones != null && salespersonDto.Phones.Any())
            {
                foreach (var phoneDto in salespersonDto.Phones)
                {
                    var phone = phoneDto.ToSalespersonPhone(salespersonId);
                    await _salespersonPhoneDataAccess.Insert(phone);
                }
            }

            CreateUserForSalesperson(salesperson);

            return CreatedAtAction(nameof(GetById), new { id = salespersonId }, salespersonDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SalespersonDto salespersonDto)
        {
            if (id != salespersonDto.SalespersonId)
                return BadRequest(new { message = "ID mismatch" });

            var existing = await _salespersonDataAccess.GetById(id);
            if (existing == null)
                return NotFound(new { message = "Salesperson not found" });

            var salesperson = salespersonDto.ToSalesperson();
            await _salespersonDataAccess.Update(salesperson);

            // Update addresses - insert new, update existing
            if (salespersonDto.Addresses != null)
            {
                foreach (var addressDto in salespersonDto.Addresses)
                {
                    var address = addressDto.ToSalespersonAddress(id);
                    if (address.AddressId > 0)
                        await _salespersonAddressDataAccess.Update(address);
                    else
                        await _salespersonAddressDataAccess.Insert(address);
                }
            }

            // Update phones - insert new, update existing
            if (salespersonDto.Phones != null)
            {
                foreach (var phoneDto in salespersonDto.Phones)
                {
                    var phone = phoneDto.ToSalespersonPhone(id);
                    if (phone.PhoneId > 0)
                        await _salespersonPhoneDataAccess.Update(phone);
                    else
                        await _salespersonPhoneDataAccess.Insert(phone);
                }
            }

            await CreateUserForSalesperson(salesperson);

            return Ok(salespersonDto);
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

        private async Task CreateUserForSalesperson(Salesperson salesperson)
        {
            var existingUser = await _userDataAccess.GetBySalespersonId(salesperson.SalespersonId);

            if (existingUser != null)
                return;

            var username = GenerateUsername(salesperson.FirstName, salesperson.LastName);
            var existingByUsername = await _userDataAccess.GetByUsername(username);
            if (existingByUsername != null)
            {
                username = $"{username}{salesperson.SalespersonId}";
            }

            var defaultPassword = _configuration["DefaultSalespersonPassword"] ?? "Welcome123!";
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(defaultPassword);

            var user = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                Email = $"{username}@salestracker.local",
                FirstName = salesperson.FirstName,
                LastName = salesperson.LastName,
                SalespersonId = salesperson.SalespersonId,
                IsActive = true
            };

            await _userDataAccess.Insert(user);
        }

        private static string GenerateUsername(string firstName, string lastName)
        {
            var first = firstName?.ToLowerInvariant().Replace(" ", "") ?? "";
            var last = lastName?.ToLowerInvariant().Replace(" ", "") ?? "";
            return $"{first}.{last}";
        }
    }
}
