using Ecommerce.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "KES";
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public DateTime? PadiAt { get; set; }
        public string? ExternalReference { get;  set; }
        public string PaymentMethod { get; set; } = null!;

        public Order Order { set; get; } = null!;

    }
}
