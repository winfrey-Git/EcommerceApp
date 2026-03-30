using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Entities
{
    public class CartItem : BaseEntity
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal lineTotal => UnitPrice * Quantity;

        public Cart Cart { get;  set; } = null!;
        public Product Product { get; set; } = null!;

    }
}
