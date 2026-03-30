using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Entities
{
    public class Review : BaseEntity
    {
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public int Rating { get; set; }
        public string Title { get; set; } = null!;
        public string? Comment { get; set; }
        public Product Product { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
    }
}
