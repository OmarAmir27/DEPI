using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Project.Models
{

    public partial class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<FeaturedProduct> FeaturedProducts { get; set; }
        public virtual DbSet<ExclusiveProduct> ExclusiveProducts { get; set; }

        public DbSet<SubCategory> SubCategories { get; set; }

        public virtual DbSet<Address> Addresses { get; set; }
        public virtual DbSet<Cart> Carts { get; set; }
        public virtual DbSet<CartItem> CartItems { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<ProductCategory> ProductCategories { get; set; }
        public virtual DbSet<ProductImage> ProductImages { get; set; }
        public virtual DbSet<Stock> Stocks { get; set; }
        public virtual DbSet<TrackingDetail> TrackingDetails { get; set; }
        public virtual DbSet<UserFavoriteProduct> UserFavoriteProducts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // مهم جداً عشان Identity tables


            modelBuilder.Entity<Product>()
       .Property(p => p.CurrentPrice)
       .HasPrecision(18, 2); // 18 digits, 2 after decimal

            modelBuilder.Entity<Product>()
                .Property(p => p.OldPrice)
                .HasPrecision(18, 2);

            // OrderItem
            modelBuilder.Entity<OrderItem>()
                .Property(o => o.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Address>(entity =>
            {
                entity.HasKey(e => e.AddressId);
                entity.HasIndex(e => e.UserId, "IX_Addresses_UserId");

                entity.Property(e => e.City).HasMaxLength(120);
                entity.Property(e => e.Country).HasMaxLength(120);
                entity.Property(e => e.DetailedAddress).HasMaxLength(120);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

                // الربط مع ApplicationUser
                entity.HasOne<ApplicationUser>(d => d.User)
                      .WithMany(p => p.Addresses)
                      .HasForeignKey(d => d.UserId)
                      .HasConstraintName("FK_Addresses_Users");
            });

            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasKey(e => e.CartId);
                entity.HasIndex(e => e.UserId, "IX_Carts_UserId");

                entity.HasOne(d => d.User)
                      .WithOne(p => p.Cart)
                      .HasForeignKey<Cart>(d => d.UserId)
                      .HasConstraintName("FK_Carts_Users");
            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasKey(e => new { e.CartId, e.ProductId });

                entity.HasOne(d => d.Cart).WithMany(p => p.CartItems)
                      .HasForeignKey(d => d.CartId)
                      .HasConstraintName("FK_CartItems_Carts");

                entity.HasOne(d => d.Product).WithMany(p => p.CartItems)
                      .HasForeignKey(d => d.ProductId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_CartItems_Products");
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.OrderId);
                entity.HasIndex(e => e.UserId, "IX_Orders_UserId");
                entity.HasIndex(e => e.OrderNo).IsUnique();

                entity.Property(e => e.OrderAmount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.OrderDate).HasDefaultValueSql("(sysutcdatetime())");
                entity.Property(e => e.OrderNo).HasMaxLength(40);

                entity.HasOne<ApplicationUser>(d => d.User)
                      .WithMany(p => p.Orders)
                      .HasForeignKey(d => d.UserId)
                      .HasConstraintName("FK_Orders_Users");
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => new { e.OrderId, e.ProductId });

                entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                      .HasForeignKey(d => d.OrderId)
                      .HasConstraintName("FK_OrderItems_Orders");

                entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                      .HasForeignKey(d => d.ProductId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_OrderItems_Products");
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);
                entity.HasIndex(e => e.UserId, "IX_Payments_UserId");

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
                entity.Property(e => e.Method).HasMaxLength(50);

                entity.HasOne<ApplicationUser>(d => d.User)
                      .WithMany(p => p.Payments)
                      .HasForeignKey(d => d.UserId)
                      .HasConstraintName("FK_Payments_Users");
            });

            // بقية الجداول العادية
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId);
                entity.HasIndex(e => e.SubCategoryId, "IX_Products_CategoryId");

                entity.Property(e => e.Name).HasMaxLength(200);

                entity.HasOne(d => d.SubCategory).WithMany(p => p.Products)
                      .HasForeignKey(d => d.SubCategoryId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_Products_Categories");
            });

            modelBuilder.Entity<ProductCategory>(entity =>
            {
                entity.HasKey(e => e.CategoryId);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Name).HasMaxLength(150);
            });

            modelBuilder.Entity<ProductImage>(entity =>
            {
                entity.HasKey(e => e.ImageId);

                entity.HasOne(d => d.Product).WithMany(p => p.ProductImages)
                      .HasForeignKey(d => d.ProductId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_ProductImages_Products");
            });

            modelBuilder.Entity<Stock>(entity =>
            {
                entity.HasKey(e => e.StockId);

                entity.HasOne(d => d.Product).WithOne(p => p.Stock)
                      .HasForeignKey<Stock>(d => d.ProductId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_Stock_Products");
            });

            //modelBuilder.Entity<TrackingDetail>(entity =>
            //{
            //    entity.HasKey(e => e.TrackingId);
            //    entity.HasIndex(e => e.OrderId, "IX_Tracking_OrderId");

            //    entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            //    entity.Property(e => e.Status).HasMaxLength(80);
            //});

            modelBuilder.Entity<UserFavoriteProduct>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.ProductId });

                entity.Property(e => e.AddedAt)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");

                entity.HasOne(d => d.Product).WithMany(p => p.UserFavoriteProducts)
                      .HasForeignKey(d => d.ProductId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_UserFavoriteProducts_Products");

                entity.HasOne<ApplicationUser>(d => d.User)
                      .WithMany(p => p.UserFavoriteProducts)
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_UserFavoriteProducts_Users");
            });
        }
    }
}
