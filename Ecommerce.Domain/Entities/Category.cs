using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get;  set; } = string.Empty;
        public string Slug { get;  set; } = String.Empty;
        public string? Description { get;  set; }
        public int? ParentCategoryId { get;  set; }

        public Category? ParentCategory { get;  set; }
        public ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public ICollection<Product> Products { get;  set; } = new List<Product>();


    }
}
