namespace Ecommerce_Project.View_Models
{
    public class ManageUserViewModel
    {
        public string UserId { get; set; } = null!;
        public AccountViewModel AccountViewModel { get; set; } = null!;

        public FavViewModel? FavViewModel { get; set; } = null!;
        public List<AddressViewModel>? Addresses { get; set; }

    }
}
