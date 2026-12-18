using System.Transactions;

namespace EyePay.Data.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public TransactionStatus TransactionStatus { get; set; }
        public Guid? AccountIdFrom { get; set; } //When topping money (Adding to account) this will be null
        public Guid? AccountIdTo { get; set; } //When Withdrawing money (Removing from account) this will be null
        public Guid? POSId { get; set; } // Point of Sale ID, if applicable
        public Guid IdempotencyKey { get; set; } // Unique key to prevent duplicate transactions, sent with the request to ensure only happening once
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

        public Account? AccountFrom { get; set; }
        public Account? AccountTo { get; set; }
        public POS? POS { get; set; }

    }
}
