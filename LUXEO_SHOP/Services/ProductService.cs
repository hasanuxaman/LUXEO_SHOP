using AutoMapper;
using LUXEO_SHOP.Data;
using LUXEO_SHOP.Models.DTOs;
using LUXEO_SHOP.Models.Entities;
using LUXEO_SHOP.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace LUXEO_SHOP.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<ProductService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync(
            string? search = null,
            string? category = null,
            bool? featured = null,
            bool? inStock = null,
            string? sortBy = null,
            string? sortOrder = "asc",
            int page = 1,
            int pageSize = 12)
        {
            try
            {
                var query = _context.Products
                    .Include(p => p.Category)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.ToLower();
                    query = query.Where(p =>
                        p.Name.ToLower().Contains(search) ||
                        p.Description.ToLower().Contains(search) ||
                        p.SKU.ToLower().Contains(search) ||
                        p.Brand != null && p.Brand.ToLower().Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(category))
                {
                    query = query.Where(p => p.Category != null && p.Category.Name == category);
                }

                if (featured.HasValue)
                {
                    query = query.Where(p => p.IsFeatured == featured.Value);
                }

                if (inStock.HasValue)
                {
                    query = query.Where(p => p.InStock == inStock.Value);
                }

                // Apply sorting
                if (!string.IsNullOrWhiteSpace(sortBy))
                {
                    query = sortBy.ToLower() switch
                    {
                        "price" => sortOrder == "desc"
                            ? query.OrderByDescending(p => p.Price)
                            : query.OrderBy(p => p.Price),
                        "name" => sortOrder == "desc"
                            ? query.OrderByDescending(p => p.Name)
                            : query.OrderBy(p => p.Name),
                        "rating" => sortOrder == "desc"
                            ? query.OrderByDescending(p => p.Rating)
                            : query.OrderBy(p => p.Rating),
                        "created" => sortOrder == "desc"
                            ? query.OrderByDescending(p => p.CreatedAt)
                            : query.OrderBy(p => p.CreatedAt),
                        _ => query.OrderByDescending(p => p.CreatedAt)
                    };
                }
                else
                {
                    query = query.OrderByDescending(p => p.CreatedAt);
                }

                // Apply pagination
                query = query.Skip((page - 1) * pageSize).Take(pageSize);

                var products = await query.ToListAsync();
                return _mapper.Map<IEnumerable<ProductDto>>(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products");
                throw;
            }
        }

        public async Task<ProductDto?> GetProductByIdAsync(Guid id)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null) return null;

                return _mapper.Map<ProductDto>(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by ID: {Id}", id);
                throw;
            }
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            try
            {
                // Check if SKU already exists
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p => p.SKU == createProductDto.SKU);

                if (existingProduct != null)
                {
                    throw new InvalidOperationException($"Product with SKU {createProductDto.SKU} already exists.");
                }

                // Check if category exists
                var category = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Id == createProductDto.CategoryId);

                if (category == null)
                {
                    throw new InvalidOperationException($"Category with ID {createProductDto.CategoryId} not found.");
                }

                // Validate and format images
                var formattedImages = new List<string>();
                if (createProductDto.Images != null)
                {
                    foreach (var image in createProductDto.Images)
                    {
                        // Check if image is already a proper data URL
                        if (!string.IsNullOrWhiteSpace(image))
                        {
                            if (image.StartsWith("data:image/"))
                            {
                                // Already a data URL
                                formattedImages.Add(image);
                            }
                            else
                            {
                                // Try to fix common issues
                                if (image.StartsWith("base64,"))
                                {
                                    // Add proper prefix
                                    formattedImages.Add("data:image/jpeg;base64," + image.Substring(7));
                                }
                                else if (!image.Contains(","))
                                {
                                    // Assume it's just base64 without prefix
                                    formattedImages.Add("data:image/jpeg;base64," + image);
                                }
                                else
                                {
                                    formattedImages.Add(image);
                                }
                            }
                        }
                    }
                }

                var product = _mapper.Map<Product>(createProductDto);
                product.Images = formattedImages;
                product.CreatedAt = DateTime.UtcNow;
                product.UpdatedAt = DateTime.UtcNow;
                product.InStock = product.StockQuantity > 0;

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return _mapper.Map<ProductDto>(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                throw;
            }
        }

        public async Task<ProductDto?> UpdateProductAsync(Guid id, UpdateProductDto updateProductDto)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null) return null;

                // Update properties if provided
                if (!string.IsNullOrWhiteSpace(updateProductDto.Name))
                    product.Name = updateProductDto.Name;

                if (!string.IsNullOrWhiteSpace(updateProductDto.Description))
                    product.Description = updateProductDto.Description;

                if (updateProductDto.Price.HasValue)
                    product.Price = updateProductDto.Price.Value;

                if (updateProductDto.OriginalPrice.HasValue)
                    product.OriginalPrice = updateProductDto.OriginalPrice.Value;

                if (!string.IsNullOrWhiteSpace(updateProductDto.SKU))
                {
                    // Check if SKU already exists for another product
                    var existingProduct = await _context.Products
                        .FirstOrDefaultAsync(p => p.SKU == updateProductDto.SKU && p.Id != id);

                    if (existingProduct != null)
                    {
                        throw new InvalidOperationException($"Product with SKU {updateProductDto.SKU} already exists.");
                    }
                    product.SKU = updateProductDto.SKU;
                }

                if (updateProductDto.StockQuantity.HasValue)
                {
                    product.StockQuantity = updateProductDto.StockQuantity.Value;
                    product.InStock = product.StockQuantity > 0;
                }

                if (!string.IsNullOrWhiteSpace(updateProductDto.Color))
                    product.Color = updateProductDto.Color;

                if (!string.IsNullOrWhiteSpace(updateProductDto.Size))
                    product.Size = updateProductDto.Size;

                if (!string.IsNullOrWhiteSpace(updateProductDto.Material))
                    product.Material = updateProductDto.Material;

                if (!string.IsNullOrWhiteSpace(updateProductDto.Brand))
                    product.Brand = updateProductDto.Brand;

                if (updateProductDto.Images != null)
                    product.Images = updateProductDto.Images;

                if (updateProductDto.IsFeatured.HasValue)
                    product.IsFeatured = updateProductDto.IsFeatured.Value;

                if (updateProductDto.IsActive.HasValue)
                    product.IsActive = updateProductDto.IsActive.Value;

                if (updateProductDto.InStock.HasValue)
                    product.InStock = updateProductDto.InStock.Value;

                if (updateProductDto.Rating.HasValue)
                    product.Rating = updateProductDto.Rating.Value;

                if (updateProductDto.ReviewCount.HasValue)
                    product.ReviewCount = updateProductDto.ReviewCount.Value;

                if (!string.IsNullOrWhiteSpace(updateProductDto.Badge))
                    product.Badge = updateProductDto.Badge;

                if (updateProductDto.CategoryId.HasValue)
                {
                    var category = await _context.Categories
                        .FirstOrDefaultAsync(c => c.Id == updateProductDto.CategoryId.Value);

                    if (category == null)
                    {
                        throw new InvalidOperationException($"Category with ID {updateProductDto.CategoryId} not found.");
                    }
                    product.CategoryId = updateProductDto.CategoryId.Value;
                }

                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return _mapper.Map<ProductDto>(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null) return false;

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ToggleProductStatusAsync(Guid id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null) return false;

                product.IsActive = !product.IsActive;
                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling product status: {Id}", id);
                throw;
            }
        }

        public async Task<int> GetTotalProductsCountAsync()
        {
            return await _context.Products.CountAsync();
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
