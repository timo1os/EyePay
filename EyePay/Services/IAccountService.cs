using EyePay.Data.Entities;
using EyePay.DTOs.Account;

namespace EyePay.Services
{
    public interface IAccountService
    {
        Task<List<Account>> GetAllAccountsAsync();
        Task<List<Account>> GetAccountsByCustomerIdAsync(Guid customerId);
        Task<Account?> GetAccountAsync(Guid id);
        Task<GetAccountDTO> CreateAccountAsync(CreateAccountDTO accountDTO);
        Task<bool> UpdateAccountAsync(UpdateAccountDTO account);
        Task<bool> DeleteAccountAsync(Guid id);

    }
}
