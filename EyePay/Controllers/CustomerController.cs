using EyePay.Data.Entities;
using EyePay.DTOs.Customer;
using EyePay.Services;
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
            GetCustomerDTO createdCustomer = await service.CreateCustomerAsync(dto);
            return Ok(createdCustomer);
        }

        [HttpPut("Update")]
        public async Task<ActionResult<GetCustomerDTO>> UpdateCustomer(UpdateCustomerDTO dto)
        {
            bool updatedCustomer = await service.UpdateCustomerAsync(dto);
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
