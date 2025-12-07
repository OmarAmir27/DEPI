using CloudinaryDotNet;
using Ecommerce_Project.Models;
using Ecommerce_Project.View_Models;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Tls;
using System.Threading.Tasks;

namespace Ecommerce_Project.Repositories
{
    public class ProductRepo : IProductRepo
    {
        private readonly AppDbContext db;
        public ProductRepo(AppDbContext db)
        {
            this.db=db;
        }

        public async Task AddToFavouriteAsync(string userId, int productId)
        {
            var exists = await db.UserFavoriteProducts.Where(ufp => ufp.UserId == userId && ufp.ProductId == productId)
                .AnyAsync();

            if(exists)
            {
                await db.UserFavoriteProducts
                    .Where(ufp => ufp.UserId == userId && ufp.ProductId == productId)
                    .ExecuteDeleteAsync();
                return;
            }

            var favProduct = new UserFavoriteProduct
            {
                UserId = userId,
                ProductId = productId
            };

            await db.UserFavoriteProducts.AddAsync(favProduct);
            await db.SaveChangesAsync();
            return;
        }

        public async Task ClearFavouriteAsync(string userId)
        {
           var list = await db.UserFavoriteProducts.Where(u=>u.UserId == userId).ToListAsync();

            if (list.Any())
            {
                db.UserFavoriteProducts.RemoveRange(list);
                await db.SaveChangesAsync();
            }

        }

        public async Task<FavViewModel> GetFavouriteProductsAsync(string userId)
        {
            var result = await db.Users.Where(u=>u.Id == userId)
                .Select(u => new FavViewModel
                {
                    FavoriteProducts = u.UserFavoriteProducts.Select(fp => new RelatedProductViewModel
                    {
                        ProductId = fp.Product.ProductId,
                        ProductName = fp.Product.Name,
                        CurrentPrice = fp.Product.CurrentPrice,
                        OldPrice = fp.Product.OldPrice,
                        Tag = fp.Product.ExclusiveProduct != null ? fp.Product.ExclusiveProduct.HighlightText : fp.Product.FeaturedProduct != null ? fp.Product.FeaturedProduct.HighlightText : null,
                        Offer = fp.Product.ExclusiveProduct != null ? fp.Product.ExclusiveProduct.Offer : null,
                        ProductImages = fp.Product.ProductImages.Select(pi => pi.Image).ToList(),

                  
                    }).ToList()
                }
                ).FirstOrDefaultAsync();

            return result ?? new FavViewModel();
        }

        public async Task<ProductInfoViewModel> GetProductDetailsAsync(int productId , string userId)
        {

            var favoriteIds = await db.UserFavoriteProducts
    .Where(f => f.UserId == userId)
    .Select(f => f.ProductId)
    .ToListAsync();



            var product = await db.Products
                .Where(p => p.ProductId == productId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Name,
                    p.Description,
                    p.CurrentPrice,
                    p.OldPrice,
                    p.Stock.Quantity, 
                    Tag = p.ExclusiveProduct !=null ? p.ExclusiveProduct.HighlightText : p.FeaturedProduct!=null ? p.FeaturedProduct.HighlightText : null,
                    Offer =p.ExclusiveProduct !=null ? p.ExclusiveProduct.Offer : null, 
                    ProductImages = p.ProductImages.Select(pi => pi.Image).ToList(),
                    SubCategoryName = p.SubCategory.Name,
                    CategoryName = p.SubCategory.Category.Name,
                    IsFavorite = favoriteIds.Contains(p.ProductId)
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return new ProductInfoViewModel(); // product not found

            var relatedProducts = await db.Products
                //.AsSplitQuery()
                .Where(p => p.ProductId != productId)
                .Select(p => new 
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    CurrentPrice = p.CurrentPrice,
                    OldPrice = p.OldPrice,
                    Tag = p.ExclusiveProduct != null ? p.ExclusiveProduct.HighlightText : p.FeaturedProduct != null ? p.FeaturedProduct.HighlightText : null,
                    Offer = p.ExclusiveProduct != null ? p.ExclusiveProduct.Offer : null,
                    ProductImages = p.ProductImages.Select(pi => pi.Image).ToList(),
                    SubCategoryName = p.SubCategory.Name,
                    CategoryName = p.SubCategory.Category.Name,
                    IsFavorite = favoriteIds.Contains(p.ProductId)

                })
                .ToListAsync();

          var  related = relatedProducts
                .Where(p => p.SubCategoryName == product.SubCategoryName ||
                            p.CategoryName == product.CategoryName).
                            Select(p =>
                new RelatedProductViewModel
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    CurrentPrice = p.CurrentPrice,
                    OldPrice = p.OldPrice,
                    Tag = p.Tag,
                    Offer = p.Offer,
                    ProductImages = p.ProductImages,
                    IsFavorite = p.IsFavorite

                }).ToList();
                

           

            // 4. تجهيز الـ view model النهائي
            var result = new ProductInfoViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.Name,
                ProductDescription = product.Description,
                CurrentPrice = product.CurrentPrice,
                OldPrice = product.OldPrice,
                Offer = product.Offer,
                Tag = product.Tag,
                InStock = product.Quantity >= 1,
                ProductImages = product.ProductImages,
                RelatedProducts = related,
                IsFavorite = product.IsFavorite
            };

            return result;
        }


        public async Task<PagedResult<ProductInfoViewModel>> GetProductsAsync(string userId,int pageSize, int currentPage, string? sort, decimal? maxPrice, string category)
        {
            var query = db.Products.AsQueryable();


            if (!string.IsNullOrWhiteSpace(category) && category.ToLower() != "all")
            {
                var cat = category.ToLower();
                query = query.Where(p => p.SubCategory.Category.Name.ToLower().Contains(cat));
            }


            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.CurrentPrice <= maxPrice.Value);
            }


            int totalRecords = await query.CountAsync();

            if (totalRecords == 0)
            {
                return new PagedResult<ProductInfoViewModel>(); // no results
            }

            var max = await query.MaxAsync(p => p.CurrentPrice);

            query = sort == "desc"
                ? query.OrderByDescending(p => p.CurrentPrice)
                : query.OrderBy(p => p.CurrentPrice);

            var result = await query
                .Skip(pageSize * (currentPage - 1))
                .Take(pageSize)
                .Select(p => new ProductInfoViewModel
                {
                    ProductId = p.ProductId,
                    CurrentPrice = p.CurrentPrice,
                    OldPrice = p.OldPrice,
                    Offer = p.ExclusiveProduct.Offer,
                    ProductImages = p.ProductImages.Select(i => i.Image).ToList(),
                    ProductName = p.Name,
                    Tag = p.FeaturedProduct.HighlightText ?? p.ExclusiveProduct.HighlightText,
                    IsFavorite = p.UserFavoriteProducts.Any(p=>p.UserId == userId)

                })
                .ToListAsync();

            return new PagedResult<ProductInfoViewModel>
            {
                CurrentPage = currentPage,
                PageSize = pageSize,
                Result = result,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
                maxPricePlaceHolder = max
            };
        }

        public async Task<PagedResult<ProductInfoViewModel>> GetProductsBySearchAsync(string userId,int pageSize, int currentPage, string? search)
        {
            var model = new PagedResult<ProductInfoViewModel>();

            var query = db.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var key = search.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(key) ||
                    p.SubCategory.Category.Name.ToLower().Contains(key) ||
                    p.SubCategory.Name.ToLower().Contains(key)
                );
            }

            int totalRecords = await query.CountAsync();

            if (totalRecords == 0)
            {
                return model; 
            }

            var max = await query.MaxAsync(p => p.CurrentPrice);

            var result = await query
                .OrderBy(p => p.CurrentPrice)
                .Skip(pageSize * (currentPage - 1))
                .Take(pageSize)
                .Select(p => new ProductInfoViewModel
                {
                    ProductId = p.ProductId,
                    CurrentPrice = p.CurrentPrice,
                    OldPrice = p.OldPrice,
                    Offer = p.ExclusiveProduct.Offer,
                    ProductImages = p.ProductImages.Select(i => i.Image).ToList(),
                    ProductName = p.Name,
                    Tag = p.FeaturedProduct.HighlightText ?? p.ExclusiveProduct.HighlightText,

                    IsFavorite = p.UserFavoriteProducts.Any(p => p.UserId == userId)
                })
                .ToListAsync();

            model.CurrentPage = currentPage;
            model.PageSize = pageSize;
            model.Result = result;
            model.TotalRecords = totalRecords;
            model.TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            model.maxPricePlaceHolder = max;

            return model;
        }

        public async  Task<PagedResult<ProductInfoViewModel>> GetProductsBySubCategoryAsync(string userId , int pageSize, int currentPage,string category)
        {

            var query = db.Products.AsQueryable();

            query = query.Where(p => p.SubCategory.Name.ToLower().Contains(category.ToLower()));



            var model = new PagedResult<ProductInfoViewModel>();

                int totalRecords = await query.CountAsync();

            if(totalRecords == 0)
            {
                return model;
            }

               query = query.OrderBy(p => p.CurrentPrice);


                var max = await query.MaxAsync(p => p.CurrentPrice);

                var result = await query.
                    Select(
                    p => new ProductInfoViewModel
                    {
                        ProductId = p.ProductId,
                        CurrentPrice = p.CurrentPrice,
                        OldPrice = p.OldPrice,
                        Offer = p.ExclusiveProduct.Offer,
                        ProductImages = p.ProductImages.Select(i => i.Image).ToList(),
                        ProductName = p.Name,
                        Tag = p.FeaturedProduct.HighlightText != null ? p.FeaturedProduct.HighlightText : p.ExclusiveProduct.HighlightText,
                        IsFavorite = p.UserFavoriteProducts.Any(p => p.UserId == userId)
                    }

                    ).Skip(pageSize * (currentPage - 1)).Take(pageSize).
                    ToListAsync();



                model.CurrentPage = currentPage;
                model.PageSize = pageSize;
                model.Result = result;
                model.TotalRecords = totalRecords;
                model.TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
                model.maxPricePlaceHolder = max;

            return model;
        }

        public async Task RemoveFromFavouriteAsync(string userId, int productId)
        {
           var product =await db.UserFavoriteProducts.FirstOrDefaultAsync(ufp => ufp.UserId == userId && ufp.ProductId == productId);
            if (product != null)
            {
                db.UserFavoriteProducts.Remove(product);
               await db.SaveChangesAsync();
                return ;
            }
            return ;
        }

        Task IProductRepo.AddToFavouriteAsync(string userId, int productId)
        {
            return AddToFavouriteAsync(userId, productId);
        }

        Task IProductRepo.RemoveFromFavouriteAsync(string userId, int productId)
        {
            return RemoveFromFavouriteAsync(userId, productId);
        }
    }
}
