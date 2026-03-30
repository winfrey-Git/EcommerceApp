using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Entities
{
    public class Shipment : BaseEntity
    {
        public int OrderId { get;  set; }
        public string Carrier { get; set; } = string.Empty;
        public string TrackingNumber { get;  set; } = string.Empty;
        public DateTime? ShippedAt { get; set; }
        public DateTime? EstimatedDelivery { get; set; }
        public DateTime? DeliveredAt { get;  set; }
        public decimal ShippingCost { get; set; }

        public Order Order { get; private set; } = null!;

    }
}
