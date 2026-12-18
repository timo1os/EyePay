using EyePay.Data.Context;
using EyePay.Data.Entities;
using EyePay.Data.Enums;
using EyePay.DTOs.Account;
using Microsoft.EntityFrameworkCore;

namespace EyePay.Services
{
    public class AccountService(AppDbContext context) : IAccountService
    {
        public async Task<GetAccountDTO> CreateAccountAsync(CreateAccountDTO accountDTO)
        {
            if (accountDTO is null || accountDTO.MerchantId == null && accountDTO.CustomerId == null)
                throw new ArgumentNullException(nameof(accountDTO), "AccountDTO cannot be null and must have either a MerchantId or CustomerId.");
            Account account = new()
            {
                Id = Guid.NewGuid(),
                Balance = accountDTO.Balance,
                CustomerId = accountDTO.CustomerId,
                MerchantId = accountDTO.MerchantId,
                DailyTransactionLimit = accountDTO.DailyTransactionLimit,
                SingleTransactionLimit = accountDTO.SingleTransactionLimit,
                DateCreated = DateTime.UtcNow,
                AccountStatus = Status.Active
            };


            string ownerName = string.Empty;
            if (account.CustomerId.HasValue)
            {
                var customer = await context.Customers.FindAsync(account.CustomerId.Value);
                ownerName = customer?.Name ?? string.Empty;
            }
            else if (account.MerchantId.HasValue)
            {
                var merchant = await context.Merchants.FindAsync(account.MerchantId.Value);
                ownerName = merchant?.Name ?? string.Empty;
            }

            await context.Accounts.AddAsync(account);
            await context.SaveChangesAsync();


            return new GetAccountDTO
            {
                AccountId = account.Id,
                AccountStatus = account.AccountStatus,
                Balance = account.Balance,
                DailyTransactionLimit = account.DailyTransactionLimit,
                SingleTransactionLimit = account.SingleTransactionLimit,
                DateCreated = account.DateCreated,
                OwnerName = account.Customer?.Name ?? account.Merchant?.Name ?? string.Empty
            };
        }


        public async Task<Account?> GetAccountAsync(Guid id)
        {
            return await context.Accounts.FindAsync(id);
        }

        public async Task<List<Account>> GetAccountsByCustomerIdAsync(Guid customerId)
        {
            return await context.Accounts.Where(a => a.CustomerId == customerId).ToListAsync();
        }

        public async Task<List<Account>> GetAllAccountsAsync()
        {
            return await context.Accounts.ToListAsync();
        }

        public async Task<bool> UpdateAccountAsync(UpdateAccountDTO account)
        {
            Account? existingAccount = await context.Accounts.FindAsync(account.Id);
            if(existingAccount is null) return false;

            existingAccount.Balance = account.Balance;
            existingAccount.DailyTransactionLimit = account.DailyTransactionLimit;
            existingAccount.SingleTransactionLimit = account.SingleTransactionLimit;
            existingAccount.AccountStatus = account.AccountStatus;

            context.Accounts.Update(existingAccount);
            await context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAccountAsync(Guid id)
        {
            Account? account = await GetAccountAsync(id);
            if(account is null)
                return false;
            context.Accounts.Remove(account);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
