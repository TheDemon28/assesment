using Application.DTOs.Common;
using Application.DTOs.Item;

namespace Application.Interfaces;

public interface IItemService
{
    Task<ApiResponse<PaginatedResult<ItemDto>>> GetAllItemsAsync(int pageNumber, int pageSize);
    Task<ApiResponse<ItemDto>> GetItemByIdAsync(int id);
    Task<ApiResponse<List<ItemDto>>> GetItemsByProductIdAsync(int productId);
    Task<ApiResponse<ItemDto>> CreateItemAsync(CreateItemDto dto);
    Task<ApiResponse<ItemDto>> UpdateItemAsync(UpdateItemDto dto);
    Task<ApiResponse<bool>> DeleteItemAsync(int id);
}
