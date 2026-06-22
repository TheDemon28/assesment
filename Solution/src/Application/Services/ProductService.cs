using Application.DTOs.Common;
using Application.DTOs.Product;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<PaginatedResult<ProductDto>>> GetAllProductsAsync(int pageNumber, int pageSize, string? searchTerm = null)
    {
        _logger.LogInformation("Getting products - Page: {PageNumber}, Size: {PageSize}, Search: {SearchTerm}", pageNumber, pageSize, searchTerm);

        var (products, totalCount) = await _unitOfWork.Products.GetProductsPagedAsync(pageNumber, pageSize, searchTerm);

        var productDtos = _mapper.Map<List<ProductDto>>(products);

        var result = new PaginatedResult<ProductDto>
        {
            Items = productDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return ApiResponse<PaginatedResult<ProductDto>>.SuccessResponse(result, "Products retrieved successfully.");
    }

    public async Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id)
    {
        _logger.LogInformation("Getting product with Id: {ProductId}", id);

        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            throw new NotFoundException(nameof(Product), id);
        }

        var productDto = _mapper.Map<ProductDto>(product);
        return ApiResponse<ProductDto>.SuccessResponse(productDto, "Product retrieved successfully.");
    }

    public async Task<ApiResponse<ProductDto>> CreateProductAsync(CreateProductDto dto, string userId)
    {
        _logger.LogInformation("Creating product: {ProductName} by user: {UserId}", dto.ProductName, userId);

        var product = _mapper.Map<Product>(dto);
        product.CreatedBy = userId;
        product.CreatedOn = DateTime.UtcNow;

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        var productDto = _mapper.Map<ProductDto>(product);
        return ApiResponse<ProductDto>.SuccessResponse(productDto, "Product created successfully.");
    }

    public async Task<ApiResponse<ProductDto>> UpdateProductAsync(UpdateProductDto dto, string userId)
    {
        _logger.LogInformation("Updating product with Id: {ProductId} by user: {UserId}", dto.Id, userId);

        var product = await _unitOfWork.Products.GetByIdAsync(dto.Id);
        if (product == null)
        {
            throw new NotFoundException(nameof(Product), dto.Id);
        }

        product.ProductName = dto.ProductName;
        product.ModifiedBy = userId;
        product.ModifiedOn = DateTime.UtcNow;

        await _unitOfWork.Products.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync();

        var productDto = _mapper.Map<ProductDto>(product);
        return ApiResponse<ProductDto>.SuccessResponse(productDto, "Product updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
    {
        _logger.LogInformation("Deleting product with Id: {ProductId}", id);

        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            throw new NotFoundException(nameof(Product), id);
        }

        await _unitOfWork.Products.DeleteAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.SuccessResponse(true, "Product deleted successfully.");
    }
}
