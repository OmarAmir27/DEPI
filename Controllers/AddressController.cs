using Ecommerce_Project.Models;
using Ecommerce_Project.Repositories;
using Ecommerce_Project.View_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Ecommerce_Project.Controllers
{
    public class AddressController : Controller
    {
        private readonly IAddressRepo addressRepo;
        private readonly UserManager<ApplicationUser> userManager;
        public AddressController(IAddressRepo addressRepo, UserManager<ApplicationUser> userManager)
        {
            this.addressRepo = addressRepo;
            this.userManager = userManager;

        }
        [HttpPost]
        public async Task<IActionResult> AddAddress([FromBody] AddressViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Json(new { success = false, message = "User not found" });

            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            await addressRepo.AddAddressAsync(userId, model);

            return Json(new { success = true, message = "Address added successfully" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            await addressRepo.DeleteAddressAsync(id);

            return Json(new { success = true, message = "Address deleted successfully" });
        }


        [HttpPost]
        public async Task<IActionResult> EditAddress([FromQuery]int id, [FromBody] AddressViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            await addressRepo.EditAddressAsync(id, model);

            return Json(new { success = true, message = "Address updated successfully" });
        }


        [HttpGet]
        public async Task<IActionResult> GetAddress(int id)
        {
            var address = await addressRepo.GetAddressByIdAsync(id);

            if (address == null)
                return Json(new { success = false });

            return Json(address);
        
        
        }
        public async Task<IActionResult> GetUserAddresses()
        {
            var userId =User.FindFirstValue(ClaimTypes.NameIdentifier);

            var addresses =await addressRepo.GetAddressesAsync(userId);

            return PartialView("_UserAddressesList", addresses);
        }


    }
}
