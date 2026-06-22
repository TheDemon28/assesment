using Domain.Entities;

namespace Application.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<Product?> GetProductWithItemsAsync(int id);
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetProductsPagedAsync(int pageNumber, int pageSize, string? searchTerm = null);
}
