using Ecommerce_Project.Repositories;
using Ecommerce_Project.View_Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Ecommerce_Project.Controllers
{
    public class ProductController : Controller 
    {
        private readonly IProductRepo productRepo;
        private readonly ICartRepo cartRepo;
        public ProductController(IProductRepo productRepo , ICartRepo cartRepo)
        {
            this.productRepo = productRepo;
            this.cartRepo = cartRepo;
        }

        public async Task<IActionResult> GetAll(
            string? sort = "desc",
            string? category = "all",
            decimal? maxPrice = null,
            int pageSize = 12,
            int currentPage = 1)
        {
            var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";

            var result = await productRepo.GetProductsAsync(userId,pageSize, currentPage, sort, maxPrice, category);
            //ViewBag.CartCount = await cartRepo.GetCartCountAsync();


            return View(result);
        }

        public async Task<IActionResult> GetBySubCategory(string category , int pageSize = 12, int currentPage = 1)
        {
            var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";
            var result = await productRepo.GetProductsBySubCategoryAsync(userId,pageSize, currentPage , category);

            return View("GetAll",result);
        }

        public async Task<IActionResult> Search(string search , int pageSize = 12, int currentPage = 1)
        {
            var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";

            var result = await productRepo.GetProductsBySearchAsync(userId,pageSize, currentPage, search);
            return View("GetAll",result);
        } 

        public async Task<IActionResult> Details(int id)
        {
            var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";
            var result = await productRepo.GetProductDetailsAsync(id , userId);
            return View(result);
        }

    }
}
