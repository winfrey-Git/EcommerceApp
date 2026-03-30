using Ecommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Interfaces.CartItems
{
    public interface ICartItemRepository
    {
        Task<CartItem?> GetCartItemByIdAsync(int id);
        Task<CartItem?> GetCartItemByProductAsync(int cartId, int productId);
        Task<IEnumerable<CartItem>> GetItemsByCartIdAsync(int cartId);
        Task AddCartItemAsync(CartItem cartItem);
        Task UpdateCartItemAsync(CartItem cartItem);
        Task DeleteCartItemAsync(int id);
        Task DeleteAllItemsByCartIdAsync(int cartId);
    }
}
