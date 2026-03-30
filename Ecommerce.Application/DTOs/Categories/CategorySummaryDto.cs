using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.DTOs.Categories
{
    public class CategorySummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int? ParentCategoryId { get; set; }

    }
}
