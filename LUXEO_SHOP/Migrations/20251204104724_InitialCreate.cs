using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LUXEO_SHOP.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OriginalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SKU = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Size = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Material = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Images = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    InStock = table.Column<bool>(type: "bit", nullable: false),
                    Rating = table.Column<float>(type: "real", nullable: false),
                    ReviewCount = table.Column<int>(type: "int", nullable: false),
                    Badge = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "ImageUrl", "IsActive", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(2943), "Premium electronics and gadgets", null, true, "Electronics", new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3131) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3306), "Luxury accessories and jewelry", null, true, "Accessories", new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3307) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3328), "Designer bags and luggage", null, true, "Bags", new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3328) },
                    { new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3333), "Luxury home decor and furniture", null, true, "Home", new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3333) },
                    { new Guid("55555555-5555-5555-5555-555555555555"), new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3337), "Premium clothing and apparel", null, true, "Clothing", new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3338) },
                    { new Guid("66666666-6666-6666-6666-666666666666"), new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3342), "Designer footwear", null, true, "Shoes", new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3342) },
                    { new Guid("77777777-7777-7777-7777-777777777777"), new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3346), "Premium beauty products", null, true, "Beauty", new DateTime(2025, 12, 4, 10, 47, 21, 656, DateTimeKind.Utc).AddTicks(3346) }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Badge", "Brand", "CategoryId", "Color", "CreatedAt", "Description", "Images", "InStock", "IsActive", "IsFeatured", "Material", "Name", "OriginalPrice", "Price", "Rating", "ReviewCount", "SKU", "Size", "StockQuantity", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Best Seller", "Luxe", new Guid("22222222-2222-2222-2222-222222222222"), "Black", new DateTime(2025, 11, 4, 10, 47, 21, 657, DateTimeKind.Utc).AddTicks(4310), "Premium leather watch with sapphire crystal", "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800&q=80", true, true, true, "Genuine Leather", "Leather Executive Watch", 399.99m, 299.99m, 4.8f, 124, "LUX-WATCH-001", null, 45, new DateTime(2025, 12, 4, 10, 47, 21, 657, DateTimeKind.Utc).AddTicks(4605) },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "New", "AudioLuxe", new Guid("11111111-1111-1111-1111-111111111111"), "Silver", new DateTime(2025, 11, 19, 10, 47, 21, 657, DateTimeKind.Utc).AddTicks(4782), "Noise cancelling wireless headphones", "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800&q=80", true, true, true, "Aluminum", "Wireless Pro Headphones", null, 349.99m, 4.9f, 89, "LUX-HP-001", null, 23, new DateTime(2025, 12, 4, 10, 47, 21, 657, DateTimeKind.Utc).AddTicks(4786) },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "Sale", "UrbanLuxe", new Guid("33333333-3333-3333-3333-333333333333"), "Navy", new DateTime(2025, 10, 5, 10, 47, 21, 657, DateTimeKind.Utc).AddTicks(4796), "Waterproof minimalist backpack", "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=800&q=80", false, true, false, "Nylon", "Minimalist Backpack", 229.99m, 189.99m, 4.7f, 56, "LUX-BAG-001", null, 0, new DateTime(2025, 12, 4, 10, 47, 21, 657, DateTimeKind.Utc).AddTicks(4797) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_IsActive",
                table: "Categories",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CreatedAt",
                table: "Products",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Products_InStock",
                table: "Products",
                column: "InStock");

            migrationBuilder.CreateIndex(
                name: "IX_Products_IsActive",
                table: "Products",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Products_IsFeatured",
                table: "Products",
                column: "IsFeatured");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Name",
                table: "Products",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Price",
                table: "Products",
                column: "Price");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SKU",
                table: "Products",
                column: "SKU",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
