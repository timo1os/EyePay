using EyePay.Data.Enums;

namespace EyePay.Data.Entities
{
    public class Merchant
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public Status Status { get; set; } = Status.Active;
        public string Name { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public MerchantCategory Category { get; set; } = null!;
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
        public ICollection<POS> POSs { get; set; } = new List<POS>();

    }
}
