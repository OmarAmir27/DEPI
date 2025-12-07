using Ecommerce_Project.Models;

namespace Ecommerce_Project.View_Models
{
    public class CheckoutViewModel
    {

        // Shipping
        public List<AddressViewModel> SavedAddresses { get; set; } = new();
        public int? SelectedAddressId { get; set; }
        public AddressViewModel NewAddress { get; set; } = new();

        // Payment (Only PayPal)
        public string PaymentMethod { get; set; } = "paypal";

        // Summary
        public List<CartItemViewModel> Items { get; set; } = new();
        public decimal Subtotal => Items.Sum(i => i.TotalPrice);
        public decimal Tax => Math.Round(Subtotal * 0.10m, 2);
        public decimal Total => Subtotal + Tax;
    }
}
