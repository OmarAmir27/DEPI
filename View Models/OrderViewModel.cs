namespace Ecommerce_Project.View_Models
{
    public class OrderViewModel
    {
        public List<AddressViewModel> SavedAddresses { get; set; } = null!;

        public string PaymentMethod { get; set; } = null!;

    }
}
