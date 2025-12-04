using System.ComponentModel.DataAnnotations;

namespace LUXEO_SHOP.Models.DTOs
{
    public class CreateProductDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        [Range(0.01, 1000000)]
        public decimal? OriginalPrice { get; set; }

        [Required]
        [StringLength(100)]
        public string SKU { get; set; } = string.Empty;

        [Required]
        [Range(0, 100000)]
        public int StockQuantity { get; set; }

        [StringLength(100)]
        public string? Color { get; set; }

        [StringLength(100)]
        public string? Size { get; set; }

        [StringLength(200)]
        public string? Material { get; set; }

        [StringLength(100)]
        public string? Brand { get; set; }

        public List<string> Images { get; set; } = new List<string>();
        public bool IsFeatured { get; set; }
        public bool InStock { get; set; } = true;

        [Range(0, 5)]
        public float Rating { get; set; }

        [Range(0, int.MaxValue)]
        public int ReviewCount { get; set; }

        [StringLength(50)]
        public string? Badge { get; set; }

        [Required]
        public Guid CategoryId { get; set; }
    }
}
