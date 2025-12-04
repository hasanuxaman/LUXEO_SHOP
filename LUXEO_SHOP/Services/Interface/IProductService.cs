using LUXEO_SHOP.Models.DTOs;
using LUXEO_SHOP.Models.Entities;

namespace LUXEO_SHOP.Services.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync(
            string? search = null,
            string? category = null,
            bool? featured = null,
            bool? inStock = null,
            string? sortBy = null,
            string? sortOrder = "asc",
            int page = 1,
            int pageSize = 12);

        Task<ProductDto?> GetProductByIdAsync(Guid id);
        Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
        Task<ProductDto?> UpdateProductAsync(Guid id, UpdateProductDto updateProductDto);
        Task<bool> DeleteProductAsync(Guid id);
        Task<bool> ToggleProductStatusAsync(Guid id);
        Task<int> GetTotalProductsCountAsync();
        Task<IEnumerable<Category>> GetCategoriesAsync();
    }
}
