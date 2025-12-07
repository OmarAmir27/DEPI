
using Ecommerce_Project.Models;
using Ecommerce_Project.View_Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Project.Repositories
{
    public class AddressRepo : IAddressRepo

    {

        private readonly AppDbContext db;
        public AddressRepo( AppDbContext db)
    {
            this.db = db;
        }
        public async Task AddAddressAsync(string userId, AddressViewModel model)
        {
            var address = new Address
            {
                UserId = userId,
                DetailedAddress = model.DetailedAddress,
                City = model.City,
                Country = model.Country,
                CreatedAt = DateTime.Now,
                AddressId = model.AddressId ?? 0,
                Tiltle = model.Title,
                IsDefault = model.IsDefault,
                PhoneNumber = model.PhoneNumber



            };

            await db.Addresses.AddAsync(address);
            await db.SaveChangesAsync();


        }

        public async Task DeleteAddressAsync(int addressId)
        {
                var address = await db.Addresses.FindAsync(addressId);
                if (address != null)
                {
                    db.Addresses.Remove(address);
                    await db.SaveChangesAsync();
                }
        }

        public async Task EditAddressAsync(int addressId, AddressViewModel model)
        {
            var address = await db.Addresses.FindAsync(addressId);
            if (address != null)
            {
                address.Country = model.Country;
                address.City = model.City;
                address.DetailedAddress = model.DetailedAddress;
                address.CreatedAt = model.CreatedAt;
                address.Tiltle = model.Title;
                address.IsDefault = model.IsDefault;
                address.PhoneNumber = model.PhoneNumber;


                await db.SaveChangesAsync();
            }
        }

        public async Task<AddressViewModel> GetAddressByIdAsync(int addressId)
        {
            var address =await db.Addresses.FindAsync(addressId);
            if (address != null)
            {
                var addressViewModel = new AddressViewModel
                {
                    AddressId = address.AddressId,
                    IsDefault = address.IsDefault ?? false,
                    Title = address.Tiltle,
                    Country =  address.Country,
                    City = address.City,
                    DetailedAddress = address.DetailedAddress,
                    CreatedAt = address.CreatedAt ?? DateTime.Now,
                    PhoneNumber = address.PhoneNumber


                };

                return addressViewModel;
            }
            return null!;
        }

        public async Task<List<AddressViewModel>> GetAddressesAsync(string userId)
        {
            var addresses =await db.Addresses
                .Where(a => a.UserId == userId)
                .Select(a => new AddressViewModel
                {
                    Title=a.Tiltle,
                    AddressId = a.AddressId,
                    IsDefault = a.IsDefault ?? false,                    
                    Country = a.Country,
                    City = a.City,
                    DetailedAddress = a.DetailedAddress,
                    CreatedAt = a.CreatedAt ?? DateTime.Now,
                    PhoneNumber = a.PhoneNumber
                }).ToListAsync();

            return addresses;
        }
    }
}
