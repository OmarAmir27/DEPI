using Ecommerce_Project.Models;
using Ecommerce_Project.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
public class CartController : Controller
{
    private readonly ICartRepo cartService;
    private readonly UserManager<ApplicationUser> userManager;

    public CartController(ICartRepo cartService, UserManager<ApplicationUser> userManager)
    {
        this.cartService = cartService;
        this.userManager = userManager;
    }

    // GET: /Cart
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var vm = await cartService.GetCartViewModelAsync(userId);
        // set ViewBag cart count for layout

        ViewBag.CartCount = vm.CartItems.Sum(i => i.Quantity);
        return View(vm);
    }

    [HttpPost]
    public async Task<JsonResult> AddToCart(int productId, int quantity = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var (success, message, cartCount) = await cartService.AddToCartAsync(userId, productId, quantity);
        return Json(new { success, message, cartCount });
    }

    [HttpPost]
    public async Task<JsonResult> UpdateQuantity(int productId, int quantity)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var (success, message, newQuantity, itemTotal, cartSubtotal) = await cartService.UpdateQuantityAsync(userId, productId, quantity);
        return Json(new { success, message, newQuantity, itemTotal, cartSubtotal });
    }

    [HttpPost]
    public async Task<JsonResult> RemoveFromCart(int productId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var (success, message, cartSubtotal) = await cartService.RemoveFromCartAsync(userId, productId);
        return Json(new { success, message, cartSubtotal });
    }
}
