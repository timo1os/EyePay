using System;
using System.Collections.Generic;
using System.Text;

namespace EyePay.DTOs.Customer
{
    public class GetCustomerDTO
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string PhoneNum { get; init; } = string.Empty;
        public string AccountStatus { get; init; } = string.Empty;
    }
}
