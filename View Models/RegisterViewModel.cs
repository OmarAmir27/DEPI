using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce_Project.View_Models
{
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; } = null!;
        [Required]
        [EmailAddress]
        [Remote(action: "IsEmailInUse", controller: "Account",ErrorMessage ="This Email Is Already Registered")]
        public string Email { get; set; } = null!;
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = null!;

    }
}
