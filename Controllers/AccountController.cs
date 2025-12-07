using Ecommerce_Project.Models;
using Ecommerce_Project.Services;
using Ecommerce_Project.View_Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApi2_AuthApi_.Services_Contracts;

namespace Ecommerce_Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService authService;
        private readonly IEmailService emailService;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly UserManager<ApplicationUser> userManager;

        public AccountController(IAuthService authService, IEmailService emailService, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            this.authService = authService;
            this.emailService = emailService;
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        [HttpGet]

        public async Task<IActionResult> IsEmailInUse(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null || (user != null && !user.EmailConfirmed))
            {
                return Json(true);
            }
            else
            {
                return Json($"Email {email} is already in use.");
            }
        }


        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            var result = await authService.ConfirmEmailAsync(userId, token);

            if (result)
            {
                return View("Success");
            }

            return View("Error");
        }
        [HttpGet]
        public async Task<IActionResult> ConfirmResetEmail(string userId, string token)
        {
            var result = await authService.ConfirmEmailAsync(userId, token);


            if (result)
            {
                var user = await userManager.FindByIdAsync(userId);

                ViewBag.Email = user.Email;

                return View("Success2");

            }

            return View("Error");
        }

        [HttpGet]
        public IActionResult Login()
        {
            var model = new LoginViewModel();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveLogin(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await authService.LoginAsync(model);
                if (result)
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            ModelState.AddModelError(string.Empty, "Invalid Email or Password");
            return View("Login", model);
        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            var model = new ForgetPasswordViewModel();
            return View(model);
        }


        [HttpPost]

        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var found = await authService.ForgetPasswordAsync(model.Email);
                if (found)
                {
                    var sent = await emailService.SendVerificationEmailAsync(model.Email, "Reset");
                    if (sent)
                    {
                        return View("GoToConfirm2", model.Email);
                    }
                }
            }
            ModelState.AddModelError(string.Empty, "Email not found.");
            return View("ForgetPassword", model);
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword([FromQuery] string email)
        {
            var user = await userManager.FindByEmailAsync(email);

            var token = await userManager.GeneratePasswordResetTokenAsync(user!);


            var resetModel = new ResetPasswordViewModel();
            ViewBag.Token = token;
            resetModel.Email = email;
            return View(resetModel);
        }

        [HttpPost]

        public async Task<IActionResult> SaveResetPassword(string token, ResetPasswordViewModel model)
        {

            if (ModelState.IsValid)
            {

                var result = await authService.ResetPasswordAsync(token, model);
                if (result)
                {
                    return View("ResetSuccess");
                }
            }
            ModelState.AddModelError(string.Empty, "Password reset failed. Please try again.");
            return View("ResetPassword", model);
        }





        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRegister(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Register", model);

            var newUser = new ApplicationUser
            {
                FullName = model.FullName,
                Email = model.Email,
            };

            var result = await authService.RegisterAsync(model);

            if (result)
            {
                var sent = await emailService.SendVerificationEmailAsync(model.Email, "Register");

                if (sent)
                {

                    ViewBag.Message = "Registration successful! Please check your email to confirm your account.";
                    return View("GoToConfirm", newUser);
                }

            }

            ModelState.AddModelError(string.Empty, "Registration failed. Please try again.");
            return View("Register", model);


        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }


        public async Task<IActionResult> ResendConfirmation(string email)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return View("Error");
            }
            else
            {
                await emailService.SendVerificationEmailAsync(email, "Register");
                return View("GoToConfirm", user);
            }
        }
    }

    }
