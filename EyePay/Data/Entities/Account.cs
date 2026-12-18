using EyePay.Data.Enums;

namespace EyePay.Data.Entities
{
    public class Account
    {
        public Guid Id { get; set; } = Guid.CreateVersion7(); //Generate a time-sortable GUID (.NET 9 and later)
        public Status AccountStatus { get; set; }
        public decimal Balance { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? MerchantId { get; set; }
        public Customer? Customer { get; set; }
        public Merchant? Merchant { get; set; }

        public decimal DailyTransactionLimit { get; set; }
        public decimal SingleTransactionLimit { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;


        public ICollection<Transaction> TransactionsFrom { get; set; } = new List<Transaction>();
        public ICollection<Transaction> TransactionsTo { get; set; } = new List<Transaction>();
    }
}
