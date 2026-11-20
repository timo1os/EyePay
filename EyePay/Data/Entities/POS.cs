using EyePay.Data.Enums;

namespace EyePay.Data.Entities
{
    public class POS
    {
        public Guid POSId { get; set; } = Guid.CreateVersion7();
        public string Location { get; set; } = string.Empty;
        public Status Status { get; set; } = Status.Active;
        public Guid MerchantId { get; set; }
        public Merchant Merchant { get; set; } = null!;

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    }
}
