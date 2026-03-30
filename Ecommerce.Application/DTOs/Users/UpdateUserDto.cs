using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.DTOs.Users
{
    public class UpdateUserDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public AddressDto? Address { get; set; }
    }
}
