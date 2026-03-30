using Ecommerce.Domain.Interfaces.Carts;
using Ecommerce.Domain.Interfaces.Categories;
using Ecommerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Ecommerce.Infrastructure.Repositories.Carts
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;
        public CartRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetCartByIdAsync(int id)
        {
            return await _context.Carts
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

        }

        public async Task<Cart?> GetCartByUserIdAsync(int userId)
        {
            return await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId && !c.IsDeleted);

        }
        public async Task<Cart?> GetCartWithItemsByUserIdAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.Items)
                  .ThenInclude(i => i.Product)
                    .ThenInclude(p => p.ProductImages)
                  .FirstOrDefaultAsync(c => c.UserId == userId && !c.IsDeleted);
        }

        public async Task AddCartAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
        }
        public Task UpdateCartAsync(Cart cart)
        {
            _context.Carts.Update(cart);
            return Task.CompletedTask;
        }

        public async Task DeleteCartAsync(int id)
        {
            var cart = await _context.Carts.FindAsync(id);
            if (cart is not null)
            {
                cart.SoftDelete();
                _context.Carts.Update(cart);
            }
        }
    }
}
