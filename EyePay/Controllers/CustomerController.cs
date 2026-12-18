using EyePay.Data.Entities;
using EyePay.DTOs.Customer;
using EyePay.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EyePay.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController(ICustomerService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Customer>>> GetAllCustomers()
        {
            return Ok(await service.GetAllCustomersAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetCustomer(Guid id)
        {
            var customer = await service.GetCustomerAsync(id);
            return customer is null ? NotFound("Customer Not found") : Ok(customer);
        }
        
        [HttpPost("Create")]
        public async Task<ActionResult<GetCustomerDTO>> CreateCustomer(CreateCustomerDTO dto)
        {
            var createdCustomer = await service.CreateCustomerAsync(dto);
            return CreatedAtAction(nameof(GetCustomer), new { id = createdCustomer.Id }, createdCustomer);
        }

        [HttpPut()]
        public async Task<ActionResult<GetCustomerDTO>> UpdateCustomer(UpdateCustomerDTO dto)
        {
            Customer customerToUpdate = new Customer
            {
                Id = dto.Id,
                Name = dto.Name ?? string.Empty,
                PhoneNum = dto.PhoneNumber ?? string.Empty
            };
            bool updatedCustomer = await service.UpdateCustomerAsync(customerToUpdate);
            return updatedCustomer is false ? NotFound("Customer Not found") : Ok(updatedCustomer);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCustomer(Guid id)
        {
            bool deleted = await service.DeleteCustomerAsync(id);
            return deleted ? NoContent() : NotFound("Customer Not found");
        }
    }
}
