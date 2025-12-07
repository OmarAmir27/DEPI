using Ecommerce_Project.Models;
using Ecommerce_Project.View_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System;
using System.Security.Claims;
using WebApi2_AuthApi_.Services_Contracts;

namespace Ecommerce_Project.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly AppDbContext db;
        private readonly IEmailService emailService;

        public AuthService(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager,IEmailService emailService , AppDbContext db)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.emailService = emailService;
            this.db = db;
        }

        public async Task<bool> ConfirmEmailAsync(string userId, string token)
        {
            var user = await userManager.FindByIdAsync(userId);
            if(user != null)
            {
              var result =await userManager.ConfirmEmailAsync(user, token);
                return result.Succeeded ? true : false;
            }
            return false;
        }

        public async Task<bool> ForgetPasswordAsync(string email)
        {
            var user =await  userManager.FindByEmailAsync(email);
            return user != null ? true : false;
        }

        public async Task<bool> LoginAsync(LoginViewModel model)
        {
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null || !user.EmailConfirmed)
            {
                return false;
            }

            var pass = await signInManager.CheckPasswordSignInAsync(user, model.Password, false);

            var cliams = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Email,user.Email!)
            };

            if (pass.Succeeded)
            {
                await signInManager.SignInWithClaimsAsync(user,true,cliams);
                return true;

            }
            return false;



        }


        public async Task<bool> RegisterAsync(RegisterViewModel model)
        {

            var userExists = await userManager.FindByEmailAsync(model.Email);

            if (userExists != null && !userExists.EmailConfirmed)
            {
                await userManager.DeleteAsync(userExists);
            }


            var newUser = new ApplicationUser
            {
                FullName = model.FullName,
                Email = model.Email,
                UserName = model.Email,

            };
            var result = await userManager.CreateAsync(newUser, model.Password);

            if (result.Succeeded)
            {
            var cart = new Cart { UserId =  newUser.Id };
            await db.Carts.AddAsync(cart);
            await db.SaveChangesAsync();
                return true;            
            }




            return false;
        }

        public async Task<bool> ResetPasswordAsync(string token, ResetPasswordViewModel model)
        {
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                var result = userManager.ResetPasswordAsync(user, token, model.Password).Result;
                return result.Succeeded ? true : false;
            }
            return false;

        }


   
    }
}
