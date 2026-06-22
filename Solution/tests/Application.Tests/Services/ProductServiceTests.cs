using Application.DTOs.Product;
using Application.Interfaces;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace Application.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<ProductService>> _loggerMock;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<ProductService>>();
        _productService = new ProductService(_unitOfWorkMock.Object, _mapperMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAllProductsAsync_ShouldReturnPaginatedResult()
    {
        // Arrange
        var products = new List<Product>
        {
            new() { Id = 1, ProductName = "Product 1", CreatedBy = "user1", CreatedOn = DateTime.UtcNow },
            new() { Id = 2, ProductName = "Product 2", CreatedBy = "user1", CreatedOn = DateTime.UtcNow }
        };

        var productDtos = new List<ProductDto>
        {
            new() { Id = 1, ProductName = "Product 1", CreatedBy = "user1", CreatedOn = DateTime.UtcNow },
            new() { Id = 2, ProductName = "Product 2", CreatedBy = "user1", CreatedOn = DateTime.UtcNow }
        };

        _unitOfWorkMock.Setup(u => u.Products.GetProductsPagedAsync(1, 10, null))
            .ReturnsAsync((products as IReadOnlyList<Product>, 2));

        _mapperMock.Setup(m => m.Map<List<ProductDto>>(It.IsAny<IReadOnlyList<Product>>()))
            .Returns(productDtos);

        // Act
        var result = await _productService.GetAllProductsAsync(1, 10);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.TotalCount);
        Assert.Equal(2, result.Data.Items.Count);
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenProductExists_ShouldReturnProduct()
    {
        // Arrange
        var product = new Product { Id = 1, ProductName = "Product 1", CreatedBy = "user1", CreatedOn = DateTime.UtcNow };
        var productDto = new ProductDto { Id = 1, ProductName = "Product 1", CreatedBy = "user1", CreatedOn = DateTime.UtcNow };

        _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(1))
            .ReturnsAsync(product);

        _mapperMock.Setup(m => m.Map<ProductDto>(product))
            .Returns(productDto);

        // Act
        var result = await _productService.GetProductByIdAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("Product 1", result.Data.ProductName);
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenProductDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(999))
            .ReturnsAsync((Product?)null);

        // Act & Assert
        await Assert.ThrowsAsync<Domain.Exceptions.NotFoundException>(
            () => _productService.GetProductByIdAsync(999));
    }

    [Fact]
    public async Task CreateProductAsync_ShouldReturnCreatedProduct()
    {
        // Arrange
        var createDto = new CreateProductDto { ProductName = "New Product" };
        var product = new Product { Id = 1, ProductName = "New Product", CreatedBy = "user1", CreatedOn = DateTime.UtcNow };
        var productDto = new ProductDto { Id = 1, ProductName = "New Product", CreatedBy = "user1", CreatedOn = DateTime.UtcNow };

        _mapperMock.Setup(m => m.Map<Product>(createDto))
            .Returns(product);

        _unitOfWorkMock.Setup(u => u.Products.AddAsync(product))
            .ReturnsAsync(product);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        _mapperMock.Setup(m => m.Map<ProductDto>(product))
            .Returns(productDto);

        // Act
        var result = await _productService.CreateProductAsync(createDto, "user1");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("New Product", result.Data.ProductName);
    }

    [Fact]
    public async Task UpdateProductAsync_WhenProductExists_ShouldReturnUpdatedProduct()
    {
        // Arrange
        var updateDto = new UpdateProductDto { Id = 1, ProductName = "Updated Product" };
        var product = new Product { Id = 1, ProductName = "Old Product", CreatedBy = "user1", CreatedOn = DateTime.UtcNow };
        var productDto = new ProductDto { Id = 1, ProductName = "Updated Product", CreatedBy = "user1", CreatedOn = DateTime.UtcNow };

        _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(1))
            .ReturnsAsync(product);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        _mapperMock.Setup(m => m.Map<ProductDto>(It.IsAny<Product>()))
            .Returns(productDto);

        // Act
        var result = await _productService.UpdateProductAsync(updateDto, "user1");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("Updated Product", result.Data.ProductName);
    }

    [Fact]
    public async Task DeleteProductAsync_WhenProductExists_ShouldReturnTrue()
    {
        // Arrange
        var product = new Product { Id = 1, ProductName = "Product 1", CreatedBy = "user1", CreatedOn = DateTime.UtcNow };

        _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(1))
            .ReturnsAsync(product);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _productService.DeleteProductAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task DeleteProductAsync_WhenProductDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(999))
            .ReturnsAsync((Product?)null);

        // Act & Assert
        await Assert.ThrowsAsync<Domain.Exceptions.NotFoundException>(
            () => _productService.DeleteProductAsync(999));
    }
}
