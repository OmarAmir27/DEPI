using Ecommerce_Project.Models;
using Ecommerce_Project.View_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.MSIdentity.Shared;

namespace Ecommerce_Project.Repositories
{
    // Services/ICartService.cs
    public interface ICartRepo
    {
        public Task<Cart> GetOrCreateCartAsync(string userId);
        Task<int> GetCartCountAsync(string userId);
        Task<CartViewModel> GetCartViewModelAsync(string userId);
        Task<(bool Success, string? Message, int CartCount)> AddToCartAsync(string userId, int productId, int quantity = 1);
        Task<(bool Success, string? Message, int NewQuantity, decimal ItemTotal, decimal CartSubtotal)> UpdateQuantityAsync(string userId, int productId, int quantity);
        Task<(bool Success, string? Message, decimal CartSubtotal)> RemoveFromCartAsync(string userId, int productId);
    }

}
