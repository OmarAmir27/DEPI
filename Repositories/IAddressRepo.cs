using Ecommerce_Project.View_Models;

namespace Ecommerce_Project.Repositories
{
    public interface IAddressRepo
    {
        public Task AddAddressAsync(string userId , AddressViewModel model);
        public Task DeleteAddressAsync(int addressId);
        public Task<List<AddressViewModel>> GetAddressesAsync(string userId);
        public Task<AddressViewModel> GetAddressByIdAsync(int addressId);
        public Task EditAddressAsync(int addressId, AddressViewModel model);
    }
}
