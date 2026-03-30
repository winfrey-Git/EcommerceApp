using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Entities
{
    public class Cart : BaseEntity
    {
        public int UserId { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal Total => Items.Sum(x => x.UnitPrice * x.Quantity);
        public int TotalItems => Items.Sum(x => x.Quantity);
    }
}
