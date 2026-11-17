using EyePay.Data.Enums;

namespace EyePay.Data.Entities
{
    public class Customer
    {
        public Guid Id { get; set; } = Guid.CreateVersion7(); //Generate a time-sortable GUID (.NET 9 and later)
        public string Name { get; set; } = string.Empty;
        public string PhoneNum { get; set; } = string.Empty;
        public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;

    }
}
