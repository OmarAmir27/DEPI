using Ecommerce_Project.Models;

namespace Ecommerce_Project.View_Models
{
    public class ProductInfoViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal CurrentPrice { get; set; }
        public decimal? OldPrice { get; set; }
        public string? Tag { get; set; }
        public int? Offer { get; set; }
        public List<string> ProductImages { get; set; } = new();
        public string? ProductDescription { get; set; }
        public bool InStock { get; set; }
        public bool IsFavorite { get; set; }
        public List<RelatedProductViewModel> RelatedProducts { get; set; } = new();
    }

}
