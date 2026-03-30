using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces.ProductImages;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Repositories.ProductImagesRepository
{
    public class ProductImageRepository : IProductImageRepository
    {
        private readonly AppDbContext _context;

        public ProductImageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductImage>> GetImagesByProductIdAsync(int productId)
        {
            return await _context.ProductImages
                .Where(pi => pi.ProductId == productId && !pi.IsDeleted)
                .OrderBy(pi => pi.DisplayOrder)
                .ToListAsync();
        }

        public async Task<ProductImage?> GetImageByIdAsync(int id)
        {
            return await _context.ProductImages
                .FirstOrDefaultAsync(pi => pi.Id == id && !pi.IsDeleted);
        }

        public async Task AddImageAsync(ProductImage image)
        {
            await _context.ProductImages.AddAsync(image);
        }

        public async Task AddImagesAsync(IEnumerable<ProductImage> images)
        {
            await _context.ProductImages.AddRangeAsync(images);
        }

        public async Task DeleteImageAsync(int id)
        {
            var image = await _context.ProductImages.FindAsync(id);
            if (image is not null)
            {
                image.SoftDelete();
                _context.ProductImages.Update(image);
            }
        }

        public async Task DeleteImagesByProductIdAsync(int productId)
        {
            var images = await _context.ProductImages
                .Where(pi => pi.ProductId == productId && !pi.IsDeleted)
                .ToListAsync();

            foreach (var image in images)
                image.SoftDelete();

            _context.ProductImages.UpdateRange(images);
        }
    }

}
