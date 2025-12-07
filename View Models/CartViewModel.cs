using Ecommerce_Project.Models;

namespace Ecommerce_Project.View_Models
{
    public class CartViewModel
    {
        public int CartId { get; set; }
        public List<CartItemViewModel> CartItems { get; set; }

        public decimal SubTotal { get; set; }

      
    }
}
