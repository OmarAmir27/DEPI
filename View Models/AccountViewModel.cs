using System.ComponentModel.DataAnnotations;

namespace Ecommerce_Project.View_Models
{
    public class AccountViewModel
    {

        [Required]
        [RegularExpression("^[a-zA-Z ]{3,50}$", ErrorMessage = "Full name must be between 3 and 50 characters and contain only letters and spaces.")]
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        [RegularExpression("^(010|011|012|015)\\d{8}$", ErrorMessage = "Invalid phone number.")]

        public string PhoneNumber { get; set; } = null!;

    }
}
