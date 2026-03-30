using Ecommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Interfaces.Shipments
{
    public interface IShipmentRepository
    {
        Task<Shipment?> GetShipmentByIdAsync(int id);
        Task<Shipment?> GetShipmentByOrderIdAsync(int orderId);
        Task<Shipment?> GetShipmentByTrackingNumberAsync(string trackingNumber);
        Task AddShipmentAsync(Shipment shipment);
        Task UpdateShipmentAsync(Shipment shipment);
    }
}
