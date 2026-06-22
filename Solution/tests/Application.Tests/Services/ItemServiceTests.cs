using Application.DTOs.Item;
using Application.Interfaces;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace Application.Tests.Services;

public class ItemServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<ItemService>> _loggerMock;
    private readonly ItemService _itemService;

    public ItemServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<ItemService>>();
        _itemService = new ItemService(_unitOfWorkMock.Object, _mapperMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetItemByIdAsync_WhenItemExists_ShouldReturnItem()
    {
        // Arrange
        var item = new Item { Id = 1, ProductId = 1, Quantity = 10 };
        var itemDto = new ItemDto { Id = 1, ProductId = 1, Quantity = 10, ProductName = "Product 1" };

        _unitOfWorkMock.Setup(u => u.Items.GetByIdAsync(1))
            .ReturnsAsync(item);

        _mapperMock.Setup(m => m.Map<ItemDto>(item))
            .Returns(itemDto);

        // Act
        var result = await _itemService.GetItemByIdAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(10, result.Data.Quantity);
    }

    [Fact]
    public async Task GetItemByIdAsync_WhenItemDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        _unitOfWorkMock.Setup(u => u.Items.GetByIdAsync(999))
            .ReturnsAsync((Item?)null);

        // Act & Assert
        await Assert.ThrowsAsync<Domain.Exceptions.NotFoundException>(
            () => _itemService.GetItemByIdAsync(999));
    }

    [Fact]
    public async Task CreateItemAsync_WhenProductExists_ShouldReturnCreatedItem()
    {
        // Arrange
        var createDto = new CreateItemDto { ProductId = 1, Quantity = 5 };
        var item = new Item { Id = 1, ProductId = 1, Quantity = 5 };
        var itemDto = new ItemDto { Id = 1, ProductId = 1, Quantity = 5, ProductName = "Product 1" };

        _unitOfWorkMock.Setup(u => u.Products.ExistsAsync(1))
            .ReturnsAsync(true);

        _mapperMock.Setup(m => m.Map<Item>(createDto))
            .Returns(item);

        _unitOfWorkMock.Setup(u => u.Items.AddAsync(item))
            .ReturnsAsync(item);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        _mapperMock.Setup(m => m.Map<ItemDto>(item))
            .Returns(itemDto);

        // Act
        var result = await _itemService.CreateItemAsync(createDto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(5, result.Data.Quantity);
    }

    [Fact]
    public async Task CreateItemAsync_WhenProductDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var createDto = new CreateItemDto { ProductId = 999, Quantity = 5 };

        _unitOfWorkMock.Setup(u => u.Products.ExistsAsync(999))
            .ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<Domain.Exceptions.NotFoundException>(
            () => _itemService.CreateItemAsync(createDto));
    }

    [Fact]
    public async Task GetItemsByProductIdAsync_WhenProductExists_ShouldReturnItems()
    {
        // Arrange
        var items = new List<Item>
        {
            new() { Id = 1, ProductId = 1, Quantity = 5 },
            new() { Id = 2, ProductId = 1, Quantity = 10 }
        };

        var itemDtos = new List<ItemDto>
        {
            new() { Id = 1, ProductId = 1, Quantity = 5, ProductName = "Product 1" },
            new() { Id = 2, ProductId = 1, Quantity = 10, ProductName = "Product 1" }
        };

        _unitOfWorkMock.Setup(u => u.Products.ExistsAsync(1))
            .ReturnsAsync(true);

        _unitOfWorkMock.Setup(u => u.Items.GetItemsByProductIdAsync(1))
            .ReturnsAsync(items);

        _mapperMock.Setup(m => m.Map<List<ItemDto>>(items))
            .Returns(itemDtos);

        // Act
        var result = await _itemService.GetItemsByProductIdAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.Count);
    }
}
