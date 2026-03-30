using Ecommerce.Domain.Enums;
using Ecommerce.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Entities
{
    public class Order : BaseEntity
    {
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.pending;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public Decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public Address ShippingAddress { get; set; } = null!;
        public decimal TotalAmount { get; set; }

        public ApplicationUser User { get; set; } = null!;
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public Payment? Payment { get; set; }
        public Shipment? Shipment { get; set; }

    }
}
