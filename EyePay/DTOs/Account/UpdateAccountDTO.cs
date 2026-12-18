using EyePay.Data.Enums;

namespace EyePay.DTOs.Account
{
    public class UpdateAccountDTO
    {
        public Guid Id { get; set; }
        public decimal Balance { get; set; }
        public decimal DailyTransactionLimit { get; set; }
        public decimal SingleTransactionLimit { get; set; }
        public Status AccountStatus { get; set; }
    }
}
