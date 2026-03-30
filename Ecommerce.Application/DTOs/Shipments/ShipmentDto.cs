using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.DTOs.Shipments
{
    public class ShipmentDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string Carrier { get; set; } = string.Empty;
        public string TrackingNumber { get; set; } = string.Empty;
        public decimal ShippingCost { get; set; }
        public DateTime? ShippedAt { get; set; }
        public DateTime? EstimatedDelivery { get; set; }
        public DateTime? DeliveredAt { get; set; }

    }
}
