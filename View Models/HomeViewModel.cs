using Ecommerce_Project.Models;

namespace Ecommerce_Project.View_Models
{
    public class HomeViewModel
    {
        public string UserId { get; set; }


        public List<ProductInfoViewModel> ExclusiveProducts { get; set; }
        public List<ProductInfoViewModel> FeaturedProducts { get; set; }


    }
}
