namespace EyePay.DTOs.Customer
{
    public record UpdateCustomerDTO
    {
        public Guid Id { get; init; }
        public string? Name { get; init; }
        public string? PhoneNum { get; init; }
    }
}
