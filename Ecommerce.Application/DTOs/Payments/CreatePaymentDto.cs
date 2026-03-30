using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.DTOs.Payments
{
    public class CreatePaymentDto
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "KES";
        public string PaymentMethod { get; set; } = string.Empty;
    }

}
