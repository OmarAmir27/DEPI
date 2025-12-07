namespace Ecommerce_Project.View_Models
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal CurrentPrice { get; set; }
        public string Image { get; set; }

        public int Quantity { get; set; }
        public decimal TotalPrice => Quantity*CurrentPrice;

    }
}
