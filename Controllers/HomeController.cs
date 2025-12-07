using Ecommerce_Project.Models;
using Ecommerce_Project.Services;
using Ecommerce_Project.View_Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Ecommerce_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly AppDbContext db;

        public HomeController(UserManager<ApplicationUser> userManager ,SignInManager<ApplicationUser> signInManager  , AppDbContext db)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.db = db;

        }

        [Authorize]
        public async Task<IActionResult> Index()
        {

            var userId =await GetUserId();

            if(userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            

          

            var model = new HomeViewModel
            {
                UserId = userId,
                FeaturedProducts = await db.FeaturedProducts.Select(
                    p=> new ProductInfoViewModel
                    {
                        ProductName = p.Product.Name,
                        CurrentPrice = p.Product.CurrentPrice,
                        ProductDescription = p.Product.Description,
                        ProductId = p.ProductId,
                        Tag = p.HighlightText,
                        OldPrice = p.Product.OldPrice,
                        ProductImages =p.Product.ProductImages.Select(i=>i.Image).ToList(),
                        IsFavorite = p.Product.UserFavoriteProducts.Any(f => f.UserId == userId),

                    }

                
                    
                    ).ToListAsync(),
                ExclusiveProducts = await db.ExclusiveProducts.Select(

                    p=> new ProductInfoViewModel
                    {
                        ProductName = p.Product.Name,
                        CurrentPrice = p.Product.CurrentPrice,
                        ProductDescription = p.Product.Description,
                        ProductId = p.ProductId,
                        Tag = p.HighlightText,
                        OldPrice = p.Product.OldPrice,
                        ProductImages = p.Product.ProductImages.Select(i => i.Image).ToList(),
                        Offer = p.Offer,
                        IsFavorite = p.Product.UserFavoriteProducts.Any(f => f.UserId == userId),

                    }
                    ).ToListAsync()
            };

    //        ViewBag.CartCount = await db.Carts
    //.Where(c => c.UserId == userId)
    //.Select(c => c.CartItems.Sum(i => i.Quantity))
    //.FirstOrDefaultAsync();



            return View("Index",model);
        }

        [Authorize]
        public async Task<IActionResult> GoToManage()
        {
            var userId =await GetUserId();

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }



            return RedirectToAction("Manage", "User", new { id = userId });
        }

        [Authorize]
        public async Task<string> GetUserId()
        {
            var calim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            if (calim != null)
            {
                var userId = calim.Value;
                     return userId;
            }

            await signInManager.SignOutAsync();
            return null!;
        }

     

       



        }
}
