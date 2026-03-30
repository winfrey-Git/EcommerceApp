using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.DTOs.Products
{
    public class CreateProductImageDto
    {
        public string Url { get; set; } = string.Empty;
        public string? AlterText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
