using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LUXEO_SHOP.Models.Entities
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OriginalPrice { get; set; }

        [Required]
        [StringLength(100)]
        public string SKU { get; set; } = string.Empty;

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
        public bool IsActive { get; set; } = true;
        public bool InStock { get; set; } = true;

        public float Rating { get; set; }
        public int ReviewCount { get; set; }

        [StringLength(50)]
        public string? Badge { get; set; }

        // Navigation Properties
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
