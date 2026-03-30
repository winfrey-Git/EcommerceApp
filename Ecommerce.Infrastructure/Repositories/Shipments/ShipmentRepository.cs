using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces.Shipments;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Repositories.Shipments
{
    public class ShipmentRepository : IShipmentRepository
    {
        private readonly AppDbContext _context;

        public ShipmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Shipment?> GetShipmentByIdAsync(int id)
        {
            return await _context.Shipments
                .Include(s => s.Order)
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
        }

        public async Task<Shipment?> GetShipmentByOrderIdAsync(int orderId)
        {
            return await _context.Shipments
                .FirstOrDefaultAsync(s => s.OrderId == orderId && !s.IsDeleted);
        }

        public async Task<Shipment?> GetShipmentByTrackingNumberAsync(string trackingNumber)
        {
            return await _context.Shipments
                .Include(s => s.Order)
                .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber && !s.IsDeleted);
        }

        public async Task AddShipmentAsync(Shipment shipment)
        {
            await _context.Shipments.AddAsync(shipment);
        }

        public Task UpdateShipmentAsync(Shipment shipment)
        {
            _context.Shipments.Update(shipment);
            return Task.CompletedTask;
        }
    }
}
