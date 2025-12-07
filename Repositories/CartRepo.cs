using Ecommerce_Project.Models;
using Ecommerce_Project.View_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.MSIdentity.Shared;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Project.Repositories
{
    public class CartRepo : ICartRepo
    {
        private readonly AppDbContext db;
        public CartRepo(AppDbContext db)
        {
            this.db = db;
            
        }

        public async Task<Cart> GetOrCreateCartAsync(string userId)
        {
            var cart = await db.Carts
                .Where(c => c.UserId == userId)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.ProductImages)
                .AsSplitQuery() 
                .FirstOrDefaultAsync();

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                db.Carts.Add(cart);
                await db.SaveChangesAsync(); 

            }

            return cart;
        }


        public async Task<int> GetCartCountAsync(string userId)
        {
            var cartCount = await db.Carts
    .Where(c => c.UserId == userId)
    .Select(c => c.CartItems.Sum(i => i.Quantity))
    .FirstOrDefaultAsync(); return cartCount;
        }

        public async Task<CartViewModel> GetCartViewModelAsync(string userId)
        {
            var cart = await GetOrCreateCartAsync(userId);

            var vm = new CartViewModel
            {
                CartId = cart.CartId,
                CartItems = cart.CartItems.Select(ci => new CartItemViewModel
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    CurrentPrice = ci.Product.CurrentPrice,
                    Quantity = ci.Quantity,
                    Image = ci.Product.ProductImages.FirstOrDefault()?.Image ?? string.Empty

                }).ToList(),

                //SubTotal = 
                //cart.CartItems.Sum(i => i.Quantity * i.Product.CurrentPrice)

            };
            var sub = vm.CartItems.Sum(i => i.TotalPrice);

            vm.SubTotal = sub;

            return vm;
        }

        public async Task<(bool Success, string? Message, int CartCount)> AddToCartAsync(string userId, int productId, int quantity = 1)
        {
            if (quantity < 1) quantity = 1;

            var product = await db.Products.FindAsync(productId);
            if (product == null) return (false, "Product not found", await GetCartCountAsync(userId));

            var cart = await GetOrCreateCartAsync(userId);

            var item = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (item == null)
            {
                item = new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    AddedAt = DateTime.UtcNow,
                    CartId = cart.CartId
                };
                db.CartItems.Add(item);
            }
            else
            {
                item.Quantity += quantity;
            }

            await db.SaveChangesAsync();

            var count = cart.CartItems.Sum(i => i.Quantity);
            return (true, null, count);
        }

        public async Task<(bool Success, string? Message, int NewQuantity, decimal ItemTotal, decimal CartSubtotal)> UpdateQuantityAsync(string userId, int productId, int quantity)
        {
            if (quantity < 1) return (false, "Invalid quantity", 0, 0, 0);

            var cart = await GetOrCreateCartAsync(userId);

            var item = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (item == null) return (false, "Item not found", 0, 0, cart.CartItems.Sum(i => i.Quantity * i.Product.CurrentPrice));

            item.Quantity = quantity;
            await db.SaveChangesAsync();

            var newItemTotal = item.Quantity * item.Product.CurrentPrice;
            var subtotal = cart.CartItems.Sum(i => i.Quantity * i.Product.CurrentPrice);

            return (true, null, item.Quantity, newItemTotal, subtotal);
        }

        public async Task<(bool Success, string? Message, decimal CartSubtotal)> RemoveFromCartAsync(string userId, int productId)
        {
            var cart = await GetOrCreateCartAsync(userId);

            var item = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (item == null) return (false, "Item not found", cart.CartItems.Sum(i => i.Quantity * i.Product.CurrentPrice));

            db.CartItems.Remove(item);
            await db.SaveChangesAsync();

            var subtotal = cart.CartItems.Where(ci => ci.Product != null).Sum(i => i.Quantity * i.Product.CurrentPrice);
            return (true, null, subtotal);
        }

    }
}
