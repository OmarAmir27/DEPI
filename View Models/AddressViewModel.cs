using System.ComponentModel.DataAnnotations;

namespace Ecommerce_Project.View_Models
{
    public class AddressViewModel
    {



        public int? AddressId { get; set; }
        public string Country { get; set; } = "Egypt";

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Detailed address is required")]
        [MinLength(10, ErrorMessage = "Address must be at least 10 characters")]
        public string DetailedAddress { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Title is required")]

        public string? Title { get; set; }


        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression("^(010|011|012|015)\\d{8}$", ErrorMessage = "Invalid phone number.")]

        public string PhoneNumber { get; set; } = null!;    


        public bool IsDefault { get; set; } = false;
    
    }
}
