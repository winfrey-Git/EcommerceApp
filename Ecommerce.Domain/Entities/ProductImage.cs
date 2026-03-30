using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Entities
{
    public class ProductImage : BaseEntity
    {
        
        public string Url { get; set; } = string.Empty;
        public string? AlterText { get; set; }
        public int DisplayOrder {  get; set; }
        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;
    }
}
