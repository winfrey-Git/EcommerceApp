using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces.CartItems;
using Ecommerce.Domain.Interfaces.Carts;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Repositories.CartItems
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly AppDbContext _context;
        public CartItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CartItem?> GetCartItemByIdAsync(int id)
        {
            return await _context.CartItems
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.Id == id && !ci.IsDeleted);
        }
        public async Task<CartItem?> GetCartItemByProductAsync(int cartId, int productId)
        {
            return await _context.CartItems
                 .FirstOrDefaultAsync(ci => ci.CartId == cartId
                && ci.ProductId == productId
                && !ci.IsDeleted);
        }
        public async Task<IEnumerable<CartItem>> GetItemsByCartIdAsync(int cartId)
        {
            return await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.CartId == cartId && !ci.IsDeleted)
                .ToListAsync();
        }
        public async Task AddCartItemAsync(CartItem cartItem)
        {
            await _context.CartItems.AddAsync(cartItem);
        }

        public Task UpdateCartItemAsync(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
            return Task.CompletedTask;
        }

        public async Task DeleteCartItemAsync(int id)
        {
            var item = await _context.CartItems.FindAsync(id);
            if (item is not null)
            {
                item.SoftDelete();
                _context.CartItems.Update(item);
            }
        }
        public async Task DeleteAllItemsByCartIdAsync(int cartId)
        {
            var items = await _context.CartItems
                .Where(ci => ci.CartId == cartId && !ci.IsDeleted)
                .ToListAsync();

            foreach (var item in items)
                item.SoftDelete();

            _context.CartItems.UpdateRange(items);
        }

    }
}
