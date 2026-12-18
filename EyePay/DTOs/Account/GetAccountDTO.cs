using EyePay.Data.Enums;

namespace EyePay.DTOs.Account
{
    public class GetAccountDTO
    {
        public Guid AccountId { get; set; }
        public Status AccountStatus { get; set; }
        public decimal Balance { get; set; }
        public decimal DailyTransactionLimit { get; set; }
        public decimal SingleTransactionLimit { get; set; }
        public DateTime DateCreated { get; set; }
        public string OwnerName { get; set; } = string.Empty;
    }
}
