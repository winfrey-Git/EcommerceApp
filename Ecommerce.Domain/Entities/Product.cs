namespace Ecommerce.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get;  set; } = string.Empty;
        public string Slug { get;  set; } = string.Empty;
        public string? Description { get;  set; } 
        public decimal Price { get;  set; }
        public int StockQuantity { get;  set; }
        public bool IsActive { get;  set; } = true;
        public int CategoryId { get; set; }


        public Category Category { get;  set; } = null!;
        public ICollection<ProductImage> ProductImages { get;  set; } = new List<ProductImage>();
        public ICollection<Review> Reviews { get;  set; } = new List<Review>();
        public ICollection<OrderItem> OrderItems { get;  set; } = new List<OrderItem>();
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();



    }
}
