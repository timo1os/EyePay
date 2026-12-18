using System;
using System.Collections.Generic;
using System.Text;

namespace EyePay.DTOs.Customer
{
    public record CreateCustomerDTO
    {
        public string Name { get; init; } = string.Empty;
        public string PhoneNum { get; init; } = string.Empty;
    }
}
