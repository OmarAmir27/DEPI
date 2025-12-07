using System.ComponentModel.DataAnnotations;

namespace Ecommerce_Project.View_Models
{
    public class ForgetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}
