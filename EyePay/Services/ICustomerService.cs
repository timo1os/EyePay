using EyePay.Data.Entities;
using EyePay.DTOs.Customer;

namespace EyePay.Services
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerAsync(Guid id);
        Task<GetCustomerDTO> CreateCustomerAsync(CreateCustomerDTO customer);
        Task<bool> UpdateCustomerAsync(UpdateCustomerDTO customer);
        Task<bool> DeleteCustomerAsync(Guid id);

    }
}
