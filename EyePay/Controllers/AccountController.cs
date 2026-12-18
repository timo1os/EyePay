using EyePay.Data.Entities;
using EyePay.DTOs.Account;
using EyePay.DTOs.Customer;
using EyePay.Services;
using Microsoft.AspNetCore.Mvc;

namespace EyePay.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(IAccountService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Account>>> GetAllAccounts()
        {
            return Ok(await service.GetAllAccountsAsync());
        }
        [HttpGet("GetAccountsOfCustomer/{customerId}")]
        public async Task<ActionResult<List<Account>>> GetAccountsByCustomerId(Guid customerId)
        {
            return Ok(await service.GetAccountsByCustomerIdAsync(customerId));
        }
        [HttpGet("GetAccount/{id}")]
        public async Task<ActionResult<Account?>> GetAccount(Guid id)
        {
            return Ok(await service.GetAccountAsync(id));
        }
        [HttpPost("Create")]
        public async Task<ActionResult<GetAccountDTO>> CreateAccount(CreateAccountDTO accountDTO)
        {
            GetAccountDTO getAccountDTO = await service.CreateAccountAsync(accountDTO);
            return Ok(getAccountDTO);
        }
        [HttpPut("Update")]
        public async Task<ActionResult<GetAccountDTO>> UpdateAccount(UpdateAccountDTO accountDTO)
        {
            Account account = new Account
            {
                Id = accountDTO.Id,
                Balance = accountDTO.Balance,
                DailyTransactionLimit = accountDTO.DailyTransactionLimit,
                SingleTransactionLimit = accountDTO.SingleTransactionLimit,
                AccountStatus = accountDTO.AccountStatus
            };
            bool updatedAccount = await service.UpdateAccountAsync(accountDTO);
            return updatedAccount is false ? NotFound("Account Not found") : Ok(updatedAccount);

        }
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<bool>> DeleteAccount(Guid id)
        {
            bool deleted = await service.DeleteAccountAsync(id);
            return deleted? NoContent() : NotFound("Account Not found");
        }
    }
}
