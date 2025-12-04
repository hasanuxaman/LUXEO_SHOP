using System.ComponentModel.DataAnnotations;

namespace LUXEO_SHOP.Models.DTOs
{
    public class UpdateProductDto
    {
        [StringLength(200)]
        public string? Name { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(0.01, 1000000)]
        public decimal? Price { get; set; }

        [Range(0.01, 1000000)]
        public decimal? OriginalPrice { get; set; }

        [StringLength(100)]
        public string? SKU { get; set; }

        [Range(0, 100000)]
        public int? StockQuantity { get; set; }

        [StringLength(100)]
        public string? Color { get; set; }

        [StringLength(100)]
        public string? Size { get; set; }

        [StringLength(200)]
        public string? Material { get; set; }

        [StringLength(100)]
        public string? Brand { get; set; }

        public List<string>? Images { get; set; }
        public bool? IsFeatured { get; set; }
        public bool? IsActive { get; set; }
        public bool? InStock { get; set; }
        public float? Rating { get; set; }
        public int? ReviewCount { get; set; }

        [StringLength(50)]
        public string? Badge { get; set; }

        public Guid? CategoryId { get; set; }
    }
}
