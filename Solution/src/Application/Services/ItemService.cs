using Application.DTOs.Common;
using Application.DTOs.Item;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ItemService> _logger;

    public ItemService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ItemService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<PaginatedResult<ItemDto>>> GetAllItemsAsync(int pageNumber, int pageSize)
    {
        _logger.LogInformation("Getting items - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);

        var (items, totalCount) = await _unitOfWork.Items.GetPagedAsync(pageNumber, pageSize);

        var itemDtos = _mapper.Map<List<ItemDto>>(items);

        var result = new PaginatedResult<ItemDto>
        {
            Items = itemDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return ApiResponse<PaginatedResult<ItemDto>>.SuccessResponse(result, "Items retrieved successfully.");
    }

    public async Task<ApiResponse<ItemDto>> GetItemByIdAsync(int id)
    {
        _logger.LogInformation("Getting item with Id: {ItemId}", id);

        var item = await _unitOfWork.Items.GetByIdAsync(id);
        if (item == null)
        {
            throw new NotFoundException(nameof(Item), id);
        }

        var itemDto = _mapper.Map<ItemDto>(item);
        return ApiResponse<ItemDto>.SuccessResponse(itemDto, "Item retrieved successfully.");
    }

    public async Task<ApiResponse<List<ItemDto>>> GetItemsByProductIdAsync(int productId)
    {
        _logger.LogInformation("Getting items for product Id: {ProductId}", productId);

        var productExists = await _unitOfWork.Products.ExistsAsync(productId);
        if (!productExists)
        {
            throw new NotFoundException(nameof(Product), productId);
        }

        var items = await _unitOfWork.Items.GetItemsByProductIdAsync(productId);
        var itemDtos = _mapper.Map<List<ItemDto>>(items);

        return ApiResponse<List<ItemDto>>.SuccessResponse(itemDtos, "Items retrieved successfully.");
    }

    public async Task<ApiResponse<ItemDto>> CreateItemAsync(CreateItemDto dto)
    {
        _logger.LogInformation("Creating item for product Id: {ProductId}", dto.ProductId);

        var productExists = await _unitOfWork.Products.ExistsAsync(dto.ProductId);
        if (!productExists)
        {
            throw new NotFoundException(nameof(Product), dto.ProductId);
        }

        var item = _mapper.Map<Item>(dto);

        await _unitOfWork.Items.AddAsync(item);
        await _unitOfWork.SaveChangesAsync();

        var itemDto = _mapper.Map<ItemDto>(item);
        return ApiResponse<ItemDto>.SuccessResponse(itemDto, "Item created successfully.");
    }

    public async Task<ApiResponse<ItemDto>> UpdateItemAsync(UpdateItemDto dto)
    {
        _logger.LogInformation("Updating item with Id: {ItemId}", dto.Id);

        var item = await _unitOfWork.Items.GetByIdAsync(dto.Id);
        if (item == null)
        {
            throw new NotFoundException(nameof(Item), dto.Id);
        }

        var productExists = await _unitOfWork.Products.ExistsAsync(dto.ProductId);
        if (!productExists)
        {
            throw new NotFoundException(nameof(Product), dto.ProductId);
        }

        item.ProductId = dto.ProductId;
        item.Quantity = dto.Quantity;

        await _unitOfWork.Items.UpdateAsync(item);
        await _unitOfWork.SaveChangesAsync();

        var itemDto = _mapper.Map<ItemDto>(item);
        return ApiResponse<ItemDto>.SuccessResponse(itemDto, "Item updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteItemAsync(int id)
    {
        _logger.LogInformation("Deleting item with Id: {ItemId}", id);

        var item = await _unitOfWork.Items.GetByIdAsync(id);
        if (item == null)
        {
            throw new NotFoundException(nameof(Item), id);
        }

        await _unitOfWork.Items.DeleteAsync(item);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.SuccessResponse(true, "Item deleted successfully.");
    }
}
