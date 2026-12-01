using Api.Models;

namespace Api.Repositories;

public interface IProductRepository
{
    Task<(List<Product> Items, int TotalCount)> GetAllAsync(
        int? categoryId, int page, int pageSize, string sortBy, bool descending);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}
