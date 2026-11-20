namespace EyePay.Data.Entities
{
    public class MerchantCategory
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = string.Empty;
        public ICollection<Merchant> Merchants { get; set; } = new List<Merchant>();
    }
}
