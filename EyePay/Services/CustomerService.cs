using EyePay.Data.Context;
using EyePay.Data.Entities;
using EyePay.DTOs.Customer;
using Microsoft.EntityFrameworkCore;

namespace EyePay.Services
{
    public class CustomerService(AppDbContext context) : ICustomerService
    {

        public async Task<GetCustomerDTO> CreateCustomerAsync(CreateCustomerDTO customerDTO)
        {
            if(customerDTO is null) throw new ArgumentNullException(nameof(customerDTO)); //No DTO has been passed to the method
            if (customerDTO.Name is null || customerDTO.PhoneNum is null) throw new ArgumentException("Customer name and phone number cannot be null.");

            Customer newCustomer = new Customer //Guid is automatically generated in the Customer class constructor
            {
                PhoneNum = customerDTO.PhoneNum,
                Name = customerDTO.Name,
                AccountStatus = Data.Enums.Status.Active
            };
            await context.Customers.AddAsync(newCustomer);
            await context.SaveChangesAsync();
            return new GetCustomerDTO
            {
                Id = newCustomer.Id,
                Name = newCustomer.Name,
                PhoneNum = newCustomer.PhoneNum,
                AccountStatus = newCustomer.AccountStatus.ToString()
            };
        }

        public async Task<bool> DeleteCustomerAsync(Guid id)
        {
            Customer? customer = await GetCustomerAsync(id);
            if (customer is null)
                return false;
            context.Customers.Remove(customer);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await context.Customers.ToListAsync();
        }

        public async Task<Customer?> GetCustomerAsync(Guid id)
        {
            return await context.Customers.FindAsync(id);
        }

        public async Task<bool> UpdateCustomerAsync(UpdateCustomerDTO customer)
        {
            Customer? existingCustomer = await context.Customers.FindAsync(customer.Id);
            if (existingCustomer is null) return false;
            existingCustomer.Name = customer.Name ?? string.Empty;
            existingCustomer.PhoneNum = customer.PhoneNum ?? string.Empty;
            context.Customers.Update(existingCustomer);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
