using Ecommerce.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.DTOs.Orders
{
    public class CreateOrderDto
    {
        public AddressDto ShippingAddress { get; set; } = null!;
        public string? Notes { get; set; }
    }
}
