using EyePay.Data.Entities;

namespace EyePay.Services
{
    public class CustomerService : ICustomerService
    {
        static List<Customer> customers = new List<Customer>
        {
            new Customer { Id = Guid.NewGuid(), Name = "John Doe", PhoneNum = "1234567890", AccountStatus = Data.Enums.AccountStatus.Active },
            new Customer { Id = Guid.NewGuid(), Name = "Jane Smith", PhoneNum = "0987654321", AccountStatus = Data.Enums.AccountStatus.Frozen },
            new Customer { Id = Guid.NewGuid(), Name = "Alice Johnson", PhoneNum = "5555555555", AccountStatus = Data.Enums.AccountStatus.Closed }
        };

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteCustomerAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await Task.FromResult(customers);
        }

        public async Task<Customer?> GetCustomerAsync(Guid id)
        {
            return await Task.FromResult(customers.FirstOrDefault(c => c.Id == id));
        }

        public async Task<bool> UpdateCustomerAsync(Customer customer)
        {
            throw new NotImplementedException();
        }
    }
}
