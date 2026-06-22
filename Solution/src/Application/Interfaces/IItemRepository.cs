using Domain.Entities;

namespace Application.Interfaces;

public interface IItemRepository : IGenericRepository<Item>
{
    Task<IReadOnlyList<Item>> GetItemsByProductIdAsync(int productId);
}
