using LUXEO_SHOP.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LUXEO_SHOP.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.SKU).IsUnique();
                entity.HasIndex(p => p.Name);
                entity.HasIndex(p => p.Price);
                entity.HasIndex(p => p.IsFeatured);
                entity.HasIndex(p => p.IsActive);
                entity.HasIndex(p => p.CreatedAt);
                entity.HasIndex(p => p.InStock);

                entity.Property(p => p.Images)
                    .HasConversion(
                        v => string.Join(';', v),
                        v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
                    );

                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Category entity
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.Name).IsUnique();
                entity.HasIndex(c => c.IsActive);
            });

            // Seed initial categories
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Electronics",
                    Description = "Premium electronics and gadgets",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Accessories",
                    Description = "Luxury accessories and jewelry",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Bags",
                    Description = "Designer bags and luggage",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Name = "Home",
                    Description = "Luxury home decor and furniture",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Name = "Clothing",
                    Description = "Premium clothing and apparel",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    Name = "Shoes",
                    Description = "Designer footwear",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                    Name = "Beauty",
                    Description = "Premium beauty products",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            // Seed initial products
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    Name = "Leather Executive Watch",
                    Description = "Premium leather watch with sapphire crystal",
                    Price = 299.99m,
                    OriginalPrice = 399.99m,
                    SKU = "LUX-WATCH-001",
                    StockQuantity = 45,
                    Color = "Black",
                    Material = "Genuine Leather",
                    Brand = "Luxe",
                    Images = new List<string> { "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800&q=80" },
                    IsFeatured = true,
                    IsActive = true,
                    InStock = true,
                    Rating = 4.8f,
                    ReviewCount = 124,
                    Badge = "Best Seller",
                    CategoryId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Name = "Wireless Pro Headphones",
                    Description = "Noise cancelling wireless headphones",
                    Price = 349.99m,
                    OriginalPrice = null,
                    SKU = "LUX-HP-001",
                    StockQuantity = 23,
                    Color = "Silver",
                    Material = "Aluminum",
                    Brand = "AudioLuxe",
                    Images = new List<string> { "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800&q=80" },
                    IsFeatured = true,
                    IsActive = true,
                    InStock = true,
                    Rating = 4.9f,
                    ReviewCount = 89,
                    Badge = "New",
                    CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                    Name = "Minimalist Backpack",
                    Description = "Waterproof minimalist backpack",
                    Price = 189.99m,
                    OriginalPrice = 229.99m,
                    SKU = "LUX-BAG-001",
                    StockQuantity = 0,
                    Color = "Navy",
                    Material = "Nylon",
                    Brand = "UrbanLuxe",
                    Images = new List<string> { "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=800&q=80" },
                    IsFeatured = false,
                    IsActive = true,
                    InStock = false,
                    Rating = 4.7f,
                    ReviewCount = 56,
                    Badge = "Sale",
                    CategoryId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    CreatedAt = DateTime.UtcNow.AddDays(-60),
                    UpdatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
