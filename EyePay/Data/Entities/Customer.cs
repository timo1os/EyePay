using EyePay.Data.Enums;

namespace EyePay.Data.Entities
{
    public class Customer
    {
        public Guid Id { get; set; } = Guid.CreateVersion7(); //Generate a time-sortable GUID (.NET 9 and later)
        public string Name { get; set; } = string.Empty;
        public string PhoneNum { get; set; } = string.Empty;
        public Status AccountStatus { get; set; } = Status.Active;
        public ICollection<FaceScan> FaceScans { get; set; } = new List<FaceScan>();
        public ICollection<Account> Accounts { get; set; } = new List<Account>();


    }
}
