namespace LUXEO_SHOP.Models.DTOs
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public string SKU { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public string? Color { get; set; }
        public string? Size { get; set; }
        public string? Material { get; set; }
        public string? Brand { get; set; }
        public List<string> Images { get; set; } = new List<string>();
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
        public bool InStock { get; set; }
        public float Rating { get; set; }
        public int ReviewCount { get; set; }
        public string? Badge { get; set; }
        public Guid CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Calculated properties
        public bool IsOnSale => OriginalPrice.HasValue && OriginalPrice > Price;
        public decimal? DiscountPercentage => IsOnSale ?
            Math.Round(((OriginalPrice!.Value - Price) / OriginalPrice.Value) * 100, 2) : null;
        public decimal? YouSave => IsOnSale ? OriginalPrice!.Value - Price : null;
    }
}
