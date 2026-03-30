using Ecommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Interfaces.ProductImages
{
    public interface IProductImageRepository
    {
        Task<IEnumerable<ProductImage>> GetImagesByProductIdAsync(int productId);
        Task<ProductImage?> GetImageByIdAsync(int id);
        Task AddImageAsync(ProductImage image);
        Task AddImagesAsync(IEnumerable<ProductImage> images);
        Task DeleteImageAsync(int id);
        Task DeleteImagesByProductIdAsync(int productId);
    }
}
