using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce_Project.Models
{
    public class ExclusiveProduct
    {

        public Guid Id { get; set; } = Guid.NewGuid();

        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public string? HighlightText { get; set; }
        
        public int? Offer { get; set; }



    }
}
