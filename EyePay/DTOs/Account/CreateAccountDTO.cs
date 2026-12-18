namespace EyePay.DTOs.Account
{
    public class CreateAccountDTO
    {
        public decimal Balance { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? MerchantId { get; set; }
        public decimal DailyTransactionLimit { get; set; }
        public decimal SingleTransactionLimit { get; set; }

    }
}
