using Ecommerce_Project.Models;
using Ecommerce_Project.Repositories;
using Ecommerce_Project.Services;
using Ecommerce_Project.View_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Ecommerce_Project.Controllers
{
    public class UserController:Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly CloudinaryService cloudService;
        private readonly IProductRepo productRepo;
        private readonly IAddressRepo addressRepo;
        public UserController(UserManager<ApplicationUser> userManager, CloudinaryService cloudService, IProductRepo productRepo,IAddressRepo addressRepo)
        {
            this.userManager = userManager;
            this.cloudService = cloudService;
            this.productRepo = productRepo;
            this.addressRepo = addressRepo;
        }

        public async Task<IActionResult> Edit(string id,ManageUserViewModel model)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null)
            {
                return(RedirectToAction("Error"));
            }

            if(ModelState.IsValid)
            {

                    user.FullName = model.AccountViewModel.FullName;
                    user.PhoneNumber = model.AccountViewModel.PhoneNumber;
                    await userManager.UpdateAsync(user);

            }

            return RedirectToAction("Manage",new { id = id});
        }







        public async Task<IActionResult> Manage(string id)
        {
            var user = await userManager.FindByIdAsync(id!);

            if (user == null)
            {
                RedirectToAction("Error");
            }

            var accountViewModel = new View_Models.AccountViewModel
            {
                FullName = user!.FullName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber!
            };

            var favList = await productRepo.GetFavouriteProductsAsync(id!);
            var adds= await addressRepo.GetAddressesAsync(id!);

            var model = new ManageUserViewModel
            {
                UserId = id!,
                AccountViewModel = accountViewModel,
                FavViewModel= favList,
                Addresses = adds

            };

            ViewBag.url = "https://res.cloudinary.com/duyijbkib/image/upload/v1764103460/ecommerce/products/vde43cbutmiwwrepu5p8.jpg";

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Favourite()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ?? "";
            var result = await productRepo.GetFavouriteProductsAsync(userId);

            return View(result);
        }

        [HttpPost]  

        public async Task  AddToFavourite(int id)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ?? "";
            await productRepo.AddToFavouriteAsync(userId, id);

        }   

        [HttpPost]
        public async Task  RemoveFromFavourite(int id)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ?? "";
            await productRepo.RemoveFromFavouriteAsync(userId, id);
        }

        [HttpPost]

        public async Task ClearAllFavourites()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ?? "";
            await productRepo.ClearFavouriteAsync(userId);
        }




        public IActionResult Error()
        {
            return View();
        }

    }
}
