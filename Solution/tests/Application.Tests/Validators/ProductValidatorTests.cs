using Application.DTOs.Product;
using Application.Validators;

namespace Application.Tests.Validators;

public class ProductValidatorTests
{
    private readonly CreateProductDtoValidator _createValidator;
    private readonly UpdateProductDtoValidator _updateValidator;

    public ProductValidatorTests()
    {
        _createValidator = new CreateProductDtoValidator();
        _updateValidator = new UpdateProductDtoValidator();
    }

    [Fact]
    public async Task CreateProductDto_WithValidData_ShouldPass()
    {
        // Arrange
        var dto = new CreateProductDto { ProductName = "Valid Product" };

        // Act
        var result = await _createValidator.ValidateAsync(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task CreateProductDto_WithEmptyName_ShouldFail()
    {
        // Arrange
        var dto = new CreateProductDto { ProductName = "" };

        // Act
        var result = await _createValidator.ValidateAsync(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "ProductName");
    }

    [Fact]
    public async Task CreateProductDto_WithLongName_ShouldFail()
    {
        // Arrange
        var dto = new CreateProductDto { ProductName = new string('A', 256) };

        // Act
        var result = await _createValidator.ValidateAsync(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "ProductName");
    }

    [Fact]
    public async Task UpdateProductDto_WithInvalidId_ShouldFail()
    {
        // Arrange
        var dto = new UpdateProductDto { Id = 0, ProductName = "Valid Product" };

        // Act
        var result = await _updateValidator.ValidateAsync(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Id");
    }

    [Fact]
    public async Task UpdateProductDto_WithValidData_ShouldPass()
    {
        // Arrange
        var dto = new UpdateProductDto { Id = 1, ProductName = "Valid Product" };

        // Act
        var result = await _updateValidator.ValidateAsync(dto);

        // Assert
        Assert.True(result.IsValid);
    }
}
