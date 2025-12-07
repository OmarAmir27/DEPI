using Ecommerce_Project.View_Models;
using Org.BouncyCastle.Bcpg;

namespace Ecommerce_Project.Repositories
{
    public interface IProductRepo
    {
        public  Task<PagedResult<ProductInfoViewModel>> GetProductsAsync(string userId, int pageSize, int currentPage, string? sort, decimal? maxPrice, string? category);
        public  Task<PagedResult<ProductInfoViewModel>> GetProductsBySubCategoryAsync(string userId, int pageSize, int currentPage, string? category);
        public Task<PagedResult<ProductInfoViewModel>> GetProductsBySearchAsync(string userId, int pageSize, int currentPage, string? search);
        public  Task<ProductInfoViewModel> GetProductDetailsAsync(int productId,string userId);
        public Task<FavViewModel>  GetFavouriteProductsAsync (string userId ); 
        public Task  AddToFavouriteAsync(string userId, int productId);    
        public Task RemoveFromFavouriteAsync(string userId, int productId);
        public Task ClearFavouriteAsync(string userId);


    }
}
