using Application.DTOs.Common;
using Application.DTOs.Product;

namespace Application.Interfaces;

public interface IProductService
{
    Task<ApiResponse<PaginatedResult<ProductDto>>> GetAllProductsAsync(int pageNumber, int pageSize, string? searchTerm = null);
    Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id);
    Task<ApiResponse<ProductDto>> CreateProductAsync(CreateProductDto dto, string userId);
    Task<ApiResponse<ProductDto>> UpdateProductAsync(UpdateProductDto dto, string userId);
    Task<ApiResponse<bool>> DeleteProductAsync(int id);
}
