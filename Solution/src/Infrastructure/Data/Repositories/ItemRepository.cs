using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

public class ItemRepository : GenericRepository<Item>, IItemRepository
{
    public ItemRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Item>> GetItemsByProductIdAsync(int productId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(i => i.Product)
            .Where(i => i.ProductId == productId)
            .ToListAsync();
    }
}
