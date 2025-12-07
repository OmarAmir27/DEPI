using Ecommerce_Project.Models;
using Ecommerce_Project.Repositories;
using Ecommerce_Project.View_Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Project.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext db;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ICartRepo cartRepo;

        public OrderController(AppDbContext db, UserManager<ApplicationUser> userManager , ICartRepo cartRepo)
        {
            this.db = db;
            this.userManager = userManager;
            this.cartRepo = cartRepo;
        }

        // GET: Checkout
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            //var user = await userManager.FindByIdAsync(userId);

            var cart = await cartRepo.GetOrCreateCartAsync(userId);

            var vm = new CheckoutViewModel
            {
                SavedAddresses = await db.Addresses
                    .Where(a => a.UserId == userId).Select(a => new AddressViewModel
                    {
                        AddressId = a.AddressId,
                        Title = a.Tiltle,
                        Country = a.Country,
                        City = a.City,
                        DetailedAddress = a.DetailedAddress,
                        PhoneNumber = a.PhoneNumber,
                        IsDefault = a.IsDefault ?? false
                    })
                    .ToListAsync(),

                Items = cart.CartItems.Select(ci => new CartItemViewModel
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    Quantity = ci.Quantity,
                    CurrentPrice = ci.Product.CurrentPrice,
                    Image = ci.Product.ProductImages.FirstOrDefault()?.Image ?? string.Empty,
                   

                }).ToList(),
            };


            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var user = await userManager.GetUserAsync(User);

            int addressId;

            // 1️⃣ المستخدم اختار عنوان محفوظ
            if (model.SelectedAddressId != null)
            {
                addressId = model.SelectedAddressId.Value;
            }
            else
            {
                // 2️⃣ المستخدم ضاف عنوان جديد
                var newAddress = new Address
                {
                    UserId = user.Id,
                    Tiltle = model.NewAddress.Title,
                    Country = model.NewAddress.Country,
                    City = model.NewAddress.City,
                    DetailedAddress = model.NewAddress.DetailedAddress,
                    PhoneNumber = model.NewAddress.PhoneNumber,
                    CreatedAt = DateTime.Now
                };

                await db.Addresses.AddAsync(newAddress);
                await db.SaveChangesAsync();

                addressId = newAddress.AddressId;  // مهم جداً
            }

            // 3️⃣ إنشاء الطلب
            var order = new Order
            {
                UserId = user.Id,
                AddressId = addressId,
                OrderAmount = model.Total,
                OrderDate = DateTime.Now,
                OrderItems = model.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.CurrentPrice
                }).ToList(),
                TrackingDetails = new TrackingDetail
                {
                    Status = "Pending",
                    CreatedAt = DateTime.Now,
                }
            };

            await db.Orders.AddAsync(order);
            await db.SaveChangesAsync();

            return RedirectToAction("Manage", "User", new { id = user.Id });
        }
    }
}
