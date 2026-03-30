using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.DTOs.Reviews
{
    public class CreateReviewDto
    {
        public int ProductId { get; set; }
        public int Rating { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Comment { get; set; }
    }
}
