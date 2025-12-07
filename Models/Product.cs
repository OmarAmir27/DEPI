using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce_Project.Models;

public partial class Product
{
    public int ProductId { get; set; }

    [ForeignKey("SubCategory")]

    public int SubCategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal? OldPrice { get; set; }
    public decimal CurrentPrice { get; set; }


    //public DateTime CreatedAt { get; set; }

    public virtual FeaturedProduct? FeaturedProduct { get; set; }
    public virtual ExclusiveProduct? ExclusiveProduct { get; set; }
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual SubCategory SubCategory { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    public virtual Stock? Stock { get; set; }

    public virtual ICollection<UserFavoriteProduct> UserFavoriteProducts { get; set; } = new List<UserFavoriteProduct>();
}
